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
    public class VisitConfiguration : IEntityTypeConfiguration<Visit>
    {
        public void Configure(EntityTypeBuilder<Visit> builder)
        {
            builder.HasKey(v => v.Id);

            builder.Property(v => v.Diagnosis)
                   .IsRequired();

            builder.HasOne(v => v.Appointment)
                    .WithOne(a => a.Visit)
                    .HasForeignKey<Visit>(v => v.AppointmentId)
                    .OnDelete(DeleteBehavior.Restrict);
        }
        }
    }
