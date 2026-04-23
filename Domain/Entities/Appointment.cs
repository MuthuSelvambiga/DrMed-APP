using drMedApp.Domain.Enums;
namespace drMedApp.Domain.Entities;
public class Appointment
{
    public int Id{get;set;}
    public DateTime AppointmentDate{get;set;}=DateTime.UtcNow;

    public int DoctorId {get;set;}
    public User Doctor{get;set;}=null!;


    public int PatientId{get;set;}
    public User Patient{get;set;}=null!;
    public AppointmentStatus Status{get;set;}= AppointmentStatus.Pending;

    public DateTime CreatedAt {get;set;}=DateTime.UtcNow;
}