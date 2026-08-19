using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations
{
    public class PrescriptionItemConfiguration
        : IEntityTypeConfiguration<PrescriptionItem>
    {
        public void Configure(EntityTypeBuilder<PrescriptionItem> builder)
        {
            builder.HasKey(pi => pi.Id);

            builder.Property(pi => pi.Quantity)
                .IsRequired()
                .HasDefaultValue(1);

            builder.Property(pi => pi.Dosage)
                .HasConversion<string>()
                .HasMaxLength(50);

            builder.Property(pi => pi.Frequency)
                .HasConversion<string>()
                .HasMaxLength(50);
            
            builder.Property(pi => pi.UnitPrice)
                .IsRequired()
                .HasColumnType("decimal(18,2)");

            builder.Property(pi => pi.Duration)
                .HasConversion<string>()
                .HasMaxLength(50);

            builder.Property(pi => pi.Instruction)
                .HasConversion<string>()
                .HasMaxLength(50);

            // PrescriptionItem -> Medicine
            builder.HasOne(pi => pi.Medicine)
                .WithMany(m => m.PrescriptionItems)
                .HasForeignKey(pi => pi.MedicineId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}