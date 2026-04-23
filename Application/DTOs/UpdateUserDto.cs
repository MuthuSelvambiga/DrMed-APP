public class UpdateUserDto
{

    public string? Name{get;set;} //null if not set
    public string? Email{get;set;}//null if not set
    public string? PhoneNumber{get;set;} //null if not set
    
    public string? Specialization{get;set;} //null if not set
    
    public bool? IsActive {get;set;}
}