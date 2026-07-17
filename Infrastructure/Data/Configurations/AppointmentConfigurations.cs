using Domain.Entities;
using Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Data.Configurations
{
    public class AppointmentConfigurations: IEntityTypeConfiguration<Appointment>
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

            builder.Property(a => a.QueueNumber).IsRequired();
            builder.Property(a => a.AppointmentDate).IsRequired();

            builder.Property(a => a.ExpectedStartTime).HasColumnType("time").IsRequired();
            builder.Property(a => a.ActualStartTime).HasColumnType("time");

            builder.HasOne(a => a.Doctor)
                   .WithMany(d => d.Appointments)
                   .HasForeignKey(a => a.DoctorId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(a => a.Patient)
                   .WithMany(p => p.Appointments)
                   .HasForeignKey(a => a.PatientId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(a => a.Visit)
                   .WithOne(v => v.Appointment)
                   .HasForeignKey<Visit>(v => v.AppointmentId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
