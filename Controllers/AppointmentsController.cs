using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using drMedApp.Infrastructure.Data;
using drMedApp.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using drMedApp.Domain.Enums;


[Route("api/[controller]")]
[ApiController]
public class AppointmentsController:ControllerBase
{
    private readonly drMedDbContext _context;

    public AppointmentsController(drMedDbContext context)
    {
        _context=context;
    }
[Authorize(Roles="admin")]
[HttpPost]
public async Task<IActionResult>CreateAppointment(CreateAppointmentDto dto)
    {
    var timeParts = dto.Slot.Split(':');

    var appointmentDate = new DateTime(
        dto.AppointmentDate.Year,
        dto.AppointmentDate.Month,
        dto.AppointmentDate.Day,
        int.Parse(timeParts[0]),
        int.Parse(timeParts[1]),
        0
    );


   if (!new[] { "00", "30" }.Contains(dto.Slot.Split(':')[1]))
{
    return BadRequest("Only 30-minute slots allowed");
}

    
    var availableSlots = GetAvailableSlotsInternal(dto.DoctorId, dto.AppointmentDate.Date);

    if (!availableSlots.Contains(dto.Slot))
    {
        return BadRequest("Slot not available");
    }
        if(await _context.Appointments
        .AnyAsync(a => a.DoctorId == dto.DoctorId &&
        a.AppointmentDate == appointmentDate && a.Status!=AppointmentStatus.Cancelled))

       
        return BadRequest("Doctor already has an appointment at this time");

        var appointment = new Appointment
    {
        DoctorId = dto.DoctorId,
        PatientId = dto.PatientId,
        AppointmentDate = appointmentDate,
        Status=AppointmentStatus.Pending,
    };
        _context.Appointments.Add(appointment);
        await _context.SaveChangesAsync();

        return Ok(new {
    message = "Appointment created successfully",
    appointmentId = appointment.Id
});
    }
[HttpGet]
public async Task<IActionResult> GetAppointments()
    {
        var appointments=await _context.Appointments.ToListAsync();
        return Ok(appointments);
    }

[Authorize(Roles="doctor")]
[HttpGet("my-doctor-appointments")]
public async Task<IActionResult> GetDoctorAppointments()
    {
        var email=User.FindFirst(ClaimTypes.Email)?.Value;
       
        var doctor=await _context.Users.FirstOrDefaultAsync(u=>u.Email==email && u.Role=="doctor" );
        
        if (doctor == null)
        
        return NotFound("Doctor not found.");
        
        var appointments=await _context.Appointments
        .Where(a=>a.DoctorId==doctor.ID)
        .ToListAsync();

        return Ok(appointments); 
}
[Authorize(Roles="patient")]
[HttpGet("my-patient-appointments")]
public async Task<IActionResult>GetPatientAppointments()
    {
        var email=User.FindFirst(ClaimTypes.Email)?.Value;

        var patient=await _context.Users.FirstOrDefaultAsync(u=>u.Email==email  && u.Role=="patient");

        if (patient == null)
        
        return NotFound("Patient not found.");

        var appointments=await _context.Appointments
        .Where(a=>a.PatientId==patient.ID)
        .Include(a=>a.Doctor)
        .Select(a=>new AppointmentResponseDto()
        {
            DoctorName=a.Doctor.Name,
            AppointmentDate=a.AppointmentDate,
            Status= a.Status
        })
        .ToListAsync();

        return Ok(appointments);
        
    }
[Authorize(Roles="admin")]
[HttpDelete("{id}")]
public async Task<IActionResult>DeleteAppointment(int id)
    {
        var appointment=await _context.Appointments.FindAsync(id);
        if (appointment==null)
        return NotFound();

        _context.Appointments.Remove(appointment);
        await _context.SaveChangesAsync();

        return Ok("Appointment deleted");


    }
    
[Authorize(Roles="doctor")]
[HttpPut("{id}/confirm")]
public async Task<IActionResult> ConfirmAppointment(int id)
{
    var appointment=await _context.Appointments.FindAsync(id);
     if (appointment==null)
     return NotFound();

    if(appointment.Status==AppointmentStatus.Cancelled || appointment.Status==AppointmentStatus.Completed)
    return BadRequest("Cannot confirn this appointment");

     appointment.Status=AppointmentStatus.Confirmed;
     await _context.SaveChangesAsync();
     return Ok("Appointment Confirmed");

}
[Authorize(Roles="doctor")]
[HttpPut("{id}/complete")]
public async Task<IActionResult> CompleteAppointment(int id)
    {
        var appointment=await _context.Appointments.FindAsync(id);
        if (appointment==null)
        return NotFound();

        if(appointment.Status!=AppointmentStatus.Confirmed)
        return BadRequest("Appointment must be confirmed first");

        appointment.Status=AppointmentStatus.Completed;
        await _context.SaveChangesAsync();
        return Ok("Appointment Completed");
    }

[Authorize(Roles="admin")]
[HttpPut("{id}/cancel")]
public async Task<IActionResult> CancelAppointment(int id)
    {
        var appointment=await _context.Appointments.FindAsync(id);
        if(appointment==null)
        return NotFound();

        appointment.Status=AppointmentStatus.Cancelled;
        await _context.SaveChangesAsync();
        return Ok("Appointment Cancelled");
    }
[HttpGet("slots")]
public IActionResult GetAvailableSlots(int doctorId, DateTime date)
{
    var slots = GetAvailableSlotsInternal(doctorId, date);
    return Ok(slots);
}


private List<string> GetAvailableSlotsInternal(int doctorId, DateTime date)
{
    var startHour = 9;
    var endHour = 17;

    var slots = new List<string>();

   
    var bookedSlots = _context.Appointments
        .Where(a => a.DoctorId == doctorId &&
                    a.AppointmentDate.Date == date.Date &&
                    a.Status != AppointmentStatus.Cancelled)
        .Select(a => a.AppointmentDate)
        .ToList();

    for (int hour = startHour; hour < endHour; hour++)
    {
      
        var slot1 = new DateTime(date.Year, date.Month, date.Day, hour, 0, 0);

      
        var slot2 = new DateTime(date.Year, date.Month, date.Day, hour, 30, 0);

        if (!bookedSlots.Contains(slot1))
        {
            slots.Add(slot1.ToString("HH:mm"));
        }

        if (!bookedSlots.Contains(slot2))
        {
            slots.Add(slot2.ToString("HH:mm"));
        }
    }

    return slots;
}


}



