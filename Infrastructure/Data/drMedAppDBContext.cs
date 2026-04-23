using Microsoft.EntityFrameworkCore;
using drMedApp.Domain.Entities;

namespace drMedApp.Infrastructure.Data;
public class drMedDbContext:DbContext
{
    public drMedDbContext(DbContextOptions<drMedDbContext> options) : base(options)
    {
        
    }
    public DbSet<User>Users{get;set;}                          

      public DbSet<Appointment>Appointments{get;set;}

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<Appointment>()
        .HasOne(a=>a.Doctor)
        .WithMany()
        .HasForeignKey(a=>a.DoctorId)
        .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Appointment>()
        .HasOne(a=>a.Patient)
        .WithMany()
        .HasForeignKey(a=>a.PatientId)
        .OnDelete(DeleteBehavior.Restrict);
    }


 }
