using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Data.Configurations
{
    public class DoctorScheduleConfiguration: IEntityTypeConfiguration<DoctorSchedule>
    {
        public void Configure(EntityTypeBuilder<DoctorSchedule> builder)
        {
            builder.HasKey(s => s.Id);

            builder.Property(s => s.ScheduleDate)
                   .HasColumnType("date")
                   .IsRequired();

            builder.Property(s => s.StartTime)
                   .HasColumnType("datetime2")
                   .IsRequired();

            builder.Property(s => s.EndTime)
                   .HasColumnType("datetime2")
                   .IsRequired();

            builder.Property(s => s.DayName)
                   .HasMaxLength(20)
                   .IsRequired();

            builder.Property(s => s.Status)
                   .HasConversion<string>() 
                   .HasMaxLength(20)
                   .IsRequired();

            builder.HasOne(s => s.Doctor)
                   .WithMany(d => d.Schedules)
                   .HasForeignKey(s => s.DoctorId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(s => s.Appointments)
                   .WithOne(a => a.DoctorSchedule)
                   .HasForeignKey(a => a.DoctorScheduleId)
                   .OnDelete(DeleteBehavior.Restrict);

        }
    }
}
