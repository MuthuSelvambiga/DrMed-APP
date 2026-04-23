namespace drMedApp.DTOs;

public class LoginDto
{
    public string Email{get;set;}=string.Empty;
    public required string  Password{get;set;}
}