public class CreateAppointmentDto
{
    public int DoctorId{get;set;}
    public int PatientId{get;set;}
    public DateTime AppointmentDate{get;set;}
     public string Slot { get; set; } =string.Empty;// "10:30"
}