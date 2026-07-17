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
    public class ClinicConfiguration: IEntityTypeConfiguration<Clinic>
    {
        public void Configure(EntityTypeBuilder<Clinic> builder)
        {
            builder.HasKey(c => c.Id);

            builder.Property(c => c.Name)
                   .IsRequired()
                   .HasMaxLength(150);

            builder.Property(c => c.Specialization)
                   .HasMaxLength(100)
                   .IsRequired(false);

            builder.Property(c => c.Location)
                   .HasMaxLength(250)
                   .IsRequired(false);

            builder.Property(c => c.PhoneExtension)
                   .HasMaxLength(15)
                   .IsRequired(false);

            builder.Property(c => c.DefaultPrice)
                   .HasColumnType("decimal(18,2)")
                   .HasDefaultValue(0);
        }

    }
}
