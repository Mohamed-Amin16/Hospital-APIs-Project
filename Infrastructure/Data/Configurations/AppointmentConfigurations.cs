using Domain.Entities;
using Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;

namespace Infrastructure.Data.Configurations
{
    public class AppointmentConfigurations : IEntityTypeConfiguration<Appointment>
    {
        public void Configure(EntityTypeBuilder<Appointment> builder)
        {
            builder.HasKey(a => a.Id);

            builder.Property(a => a.Status)
                   .HasConversion(
                       s => s.ToString(),
                       s => (AppointmentStatus)Enum.Parse(typeof(AppointmentStatus), s))
                   .HasMaxLength(20)
                   .IsRequired();

            builder.Property(a => a.CreatedBy)
                   .HasConversion(
                       c => c.ToString(),
                       c => (CreatedByRole)Enum.Parse(typeof(CreatedByRole), c))
                   .HasMaxLength(20)
                   .IsRequired();

            builder.Property(a => a.QueueNumber).IsRequired();
            builder.Property(a => a.AppointmentDate).IsRequired();
            builder.Property(a => a.ScheduledTime).HasColumnType("time").IsRequired();
            builder.Property(a => a.ExpectedStartTime).HasColumnType("time").IsRequired();
            builder.Property(a => a.ActualStartTime).HasColumnType("time");

            builder.HasOne(a => a.Patient)
                   .WithMany(p => p.Appointments)
                   .HasForeignKey(a => a.PatientId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(a => a.DoctorSchedule)
                   .WithMany(s => s.Appointments)
                   .HasForeignKey(a => a.DoctorScheduleId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(a => a.CreatedByEmployee)
                   .WithMany(e => e.CreatedAppointments)
                   .HasForeignKey(a => a.CreatedByEmployeeId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(a => a.Visit)
                   .WithOne(v => v.Appointment)
                   .HasForeignKey<Visit>(v => v.AppointmentId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.Property(a => a.Price)
                   .HasColumnType("decimal(18,2)")
                   .IsRequired();

            builder.HasOne(a => a.Visit)
                .WithOne(v => v.Appointment)
                .HasForeignKey<Visit>(v => v.AppointmentId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}