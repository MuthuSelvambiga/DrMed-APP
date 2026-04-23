using drMedApp.Domain.Enums;
public class AppointmentResponseDto
{
    public string? DoctorName{get;set;}
    public DateTime AppointmentDate{get;set;}
    public AppointmentStatus Status{get;set;}
}