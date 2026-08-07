using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations
{
    public class RadiologyTestConfiguration : IEntityTypeConfiguration<RadiologyTest>
    {
        public void Configure(EntityTypeBuilder<RadiologyTest> builder)
        {
            builder.HasKey(t => t.Id);

            builder.Property(t => t.Code)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(t => t.Name)
                .IsRequired()
                .HasMaxLength(150);

            builder.Property(t => t.ScanType)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(t => t.Price)
                .HasPrecision(18, 2); 

            builder.Property(t => t.Description)
                .HasMaxLength(500);

            builder.HasIndex(t => t.Code)
                .IsUnique();
        }
    }
}