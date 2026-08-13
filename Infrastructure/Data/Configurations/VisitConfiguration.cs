using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations
{
    public class VisitConfiguration : IEntityTypeConfiguration<Visit>
    {
        public void Configure(EntityTypeBuilder<Visit> builder)
        {
            builder.HasKey(v => v.Id);

            builder.Property(v => v.PatientName)
                .IsRequired()
                .HasMaxLength(150);

            builder.Property(v => v.DoctorName)
                .IsRequired()
                .HasMaxLength(150);
            builder.Property(v => v.Diagnosis)
                .HasMaxLength(1000)
                .IsRequired(false);
            
            builder.HasOne(v => v.Patient)
                .WithMany(p => p.Visits)
                .HasForeignKey(v => v.PatientId)
                .OnDelete(DeleteBehavior.Restrict);
            
            // 1. علاقة Appointment (One-to-One)
            builder.HasOne(v => v.Appointment)
                .WithOne(a => a.Visit)
                .HasForeignKey<Visit>(v => v.AppointmentId)
                .OnDelete(DeleteBehavior.SetNull);

            // 2. علاقة Prescription (One-to-One)
            builder.HasOne(v => v.Prescription)
                .WithOne(p => p.Visit)
                .HasForeignKey<Prescription>(p => p.VisitId)
                .OnDelete(DeleteBehavior.Cascade);

            // 3. علاقات Radiology & Lab (One-to-Many)
            builder.HasMany(v => v.RadiologyRequests)
                .WithOne(r => r.Visit)
                .HasForeignKey(r => r.VisitId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(v => v.LabRequests)
                .WithOne(l => l.Visit)
                .HasForeignKey(l => l.VisitId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}