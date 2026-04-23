using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using drMedApp.Infrastructure.Data;
using drMedApp.Domain.Entities;
using Microsoft.AspNetCore.Authorization;

namespace drMedApp.Controllers;

[ApiController]
[Route("api/[controller]")]

public class UsersController:ControllerBase
{
    private readonly drMedDbContext _context;
    public UsersController(drMedDbContext context)
    {
        _context=context;
    }



[Authorize(Roles="admin")]
[HttpPost("create-admin")]
    public async Task<IActionResult>CreateAdmin(CreateAdminDto dto)
    {
        if(_context.Users.Any(u=>u.Email.ToLower()==dto.Email.ToLower()))
             return BadRequest("Email already exists");
             
        var admin=new User
        {
        Name = dto.Name,
        Email = dto.Email,
        Password=BCrypt.Net.BCrypt.HashPassword(dto.Password),
        PhoneNumber = dto.PhoneNumber,
        Role = "admin",
        IsActive = true
        };
          if(!dto.Email.EndsWith("@drmed.com"))
        return BadRequest("Admin email must be @drmed.com");
        _context.Users.Add(admin);
        await _context.SaveChangesAsync();
        return Ok("Admin created");
    }

[Authorize(Roles="admin")]
[HttpPost("create-doctor")]
    public async Task<IActionResult>CreateDoctor(CreateDoctorDto dto)
    {
        if(_context.Users.Any(u=>u.Email.ToLower()==dto.Email.ToLower()))
            return BadRequest("Email already exists");
        var doctor=new User
        {
        Name = dto.Name,
        Email = dto.Email,
        Password = BCrypt.Net.BCrypt.HashPassword(dto.Password),
        PhoneNumber = dto.PhoneNumber,
        Role = "doctor",
        Specialization = dto.Specialization,
        IsActive = true
        };
        if(!dto.Email.EndsWith("@drmed.com"))
        return BadRequest("Doctor email must be @drmed.com");
        
        _context.Users.Add(doctor);
        await _context.SaveChangesAsync();
        return Ok("Doctor created");
    }

[HttpPost("register-patient")]
public async Task<IActionResult> RegisterPatient(CreatePatientDto dto)
{
    if(_context.Users.Any(u=>u.Email.ToLower()==dto.Email.ToLower()))
    return BadRequest("Email already exists");

     if(dto.Email.EndsWith("drmed.com"))
        return BadRequest("Patients cannot use drmed.com emails");

    var patient = new User
    {
        Name = dto.Name,
        Email = dto.Email,
        Password=BCrypt.Net.BCrypt.HashPassword(dto.Password),
        PhoneNumber = dto.PhoneNumber,
        Role = "patient",
        IsActive = true
    };
   
    _context.Users.Add(patient);

    await _context.SaveChangesAsync();

    return Ok("Patient registered");
}
[Authorize(Roles="admin")]
[HttpPost("create-patient")]

public async Task<IActionResult> CreatePatient(CreatePatientDto dto)
{
    if(_context.Users.Any(u=>u.Email.ToLower()==dto.Email.ToLower()))
    return BadRequest("Email already exists");

      if(dto.Email.EndsWith("drmed.com"))
    return BadRequest("Patient cannot use drmed.com emails");

    var patient = new User
    {
        Name = dto.Name,
        Email = dto.Email,
          Password=BCrypt.Net.BCrypt.HashPassword(dto.Password),
        PhoneNumber = dto.PhoneNumber,
        Role = "patient",
        IsActive = true
    };
  
    _context.Users.Add(patient);

    await _context.SaveChangesAsync();

    return Ok("Patient Created");
}

[Authorize(Roles="admin")]
[HttpPut("{id}")]
public async Task<IActionResult>UpdateUser(int id,UpdateUserDto dto)
    {
        var user=await _context.Users.FindAsync(id);
        if(user==null)
        return NotFound();

        if(dto.Name!=null)
            user.Name=dto.Name;

        if(dto.Email!=null)
        {
            if(_context.Users.Any(u=>u.Email==dto.Email && u.ID!=id))
            return BadRequest("Email exists");

            user.Email=dto.Email;
        }

    if(dto.PhoneNumber!=null)
        user.PhoneNumber=dto.PhoneNumber;

    if(dto.Specialization!=null)
        user.Specialization=dto.Specialization;

    if(dto.IsActive!=null)
        user.IsActive=dto.IsActive.Value;

    await _context.SaveChangesAsync();

    return Ok("User updated");

    }

}
/*
    [HttpGet("all")]
    public async Task<IActionResult>GetAllUsers()
    {
            var users =await _context.Users.ToListAsync();
            return Ok(users);
    }
[Authorize(Roles="admin")]
    [HttpPatch("{id}")]
    public async Task<IActionResult>UpdateUser(int id,[FromBody] UpdateUserDto dto)
    {
        var user=await _context.Users.FindAsync(id);

        if (user==null)
        return NotFound(new {message=$"User with ID {id} not found."});

        //only update fields that are provided(not null)
        if(!string.IsNullOrWhiteSpace(dto.Name))
        user.Name=dto.Name;

        if(!string.IsNullOrWhiteSpace(dto.Email))
        user.Email=dto.Email;

        if(!string.IsNullOrWhiteSpace(dto.PhoneNumber))
        user.PhoneNumber=dto.PhoneNumber;

        if(!string.IsNullOrWhiteSpace(dto.Role))
        user.Role=dto.Role;

        if(!string.IsNullOrWhiteSpace(dto.Specialization))
        user.Specialization=dto.Specialization;

        await _context.SaveChangesAsync();

        return Ok(new {message="User updated successfully"});

    }
//Delete: api/users/{id}
[HttpDelete("{id}")]
[Authorize(Roles="admin")]
public async Task<IActionResult> DeleteUser(int id)
    {
        var user=await _context.Users.FindAsync(id);

        if(user==null)
        return NotFound(new{message=$"User with ID{id} not found."});

        if(!user.IsActive)
        return BadRequest(new{message="User is already deleted."});

        //soft delete - just mark inactive
        user.IsActive=false;
        await _context.SaveChangesAsync();
        return Ok(new{message=$"User with ID{id} has been deactivated."});
}
    [HttpGet("active")]
    [Authorize(Roles="admin")]
    public async Task <IActionResult> GetAllActiveUsers()
    {
        var users=await _context.Users
        .Where(u=>u.IsActive) //only return active users
        .ToListAsync();

        return Ok(users);
    }
}*/
