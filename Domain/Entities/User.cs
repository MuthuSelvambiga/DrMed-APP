namespace drMedApp.Domain.Entities;
public class User
{
    public int ID {get;set;}
    public string Name{get;set;}=string.Empty;
    public string Email{get;set;}=string.Empty;
    public required string Password {get;set;}
    public string PhoneNumber {get;set;}=string.Empty;
    public string Role{get;set;}=string.Empty; //doctor,patient,admin
    public string? Specialization{get;set;}//only for doctors
    public bool IsActive {get;set;}=true;
    public DateTime CreatedAt {get;set;}=DateTime.UtcNow;

}