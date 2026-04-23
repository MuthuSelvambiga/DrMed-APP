using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using drMedApp.Infrastructure.Data;
using drMedApp.DTOs;

namespace drMedApp.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController:ControllerBase
{
    private readonly drMedDbContext _context;
    private readonly IConfiguration _configuration;

    public AuthController(drMedDbContext context,IConfiguration configuration)
    {
        _context=context;
        _configuration=configuration;
    }
    [HttpPost("login")]
    public IActionResult Login(LoginDto dto)
    {
        var user=_context.Users.FirstOrDefault(u=>u.Email==dto.Email );
        
        if (user==null)
            return Unauthorized("Invalid credentials");
        
        bool valid=BCrypt.Net.BCrypt.Verify(dto.Password,user.Password);
        
        if(!valid)
        return Unauthorized("Invalid Credentials");
        
        var claims=new[]
        {
            //new Claim(ClaimTypes.NameIdentifier,user.ID.ToString()),
            new Claim(ClaimTypes.Email,user.Email),
            new Claim(ClaimTypes.Role,user.Role)
        };

        var key=new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!)
        );
        var creds=new SigningCredentials(key,SecurityAlgorithms.HmacSha256);

      var token = new JwtSecurityToken(
    issuer: _configuration["Jwt:Issuer"],
    audience: _configuration["Jwt:Audience"],
    claims: claims,
    notBefore: null,
    expires: DateTime.Now.AddHours(1),
    signingCredentials: creds
);
        return Ok(new
        {
            token=new JwtSecurityTokenHandler().WriteToken(token)
        });
    
    }
}
