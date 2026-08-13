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
    public class PatientConfiguration : IEntityTypeConfiguration<Patient>
    {
        public void Configure(EntityTypeBuilder<Patient> builder)
        {
            builder.HasKey(p => p.Id);

            builder.Property(p => p.BloodType)
                   .HasMaxLength(10)
                   .IsRequired(false);


            builder.Property(p => p.ChronicDiseases)
                   .HasColumnType("nvarchar(max)")
                   .IsRequired(false);

            builder.Property(p => p.EmergencyContact)
                   .HasMaxLength(100)
                   .IsRequired(false);

            builder.Property(p => p.Notes)
                   .HasColumnType("nvarchar(max)")
                   .IsRequired(false);

            builder.HasOne(p => p.User)
                   .WithOne(u => u.Patient)
                   .HasForeignKey<Patient>(p => p.UserId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
