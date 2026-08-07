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
                .HasMaxLength(1000);

        }
    }
}