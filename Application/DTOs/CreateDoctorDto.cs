public class CreateDoctorDto
{
    public required string Name{get;set;}
    public required string Email{get;set;}
    public required string Password{get;set;}
    public required string PhoneNumber{get;set;}
    public string? Specialization{get;set;}
}