using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations
{
    public class PharmacyInventoryConfiguration : IEntityTypeConfiguration<PharmacyInventory>
    {
        public void Configure(EntityTypeBuilder<PharmacyInventory> builder)
        {
            builder.HasKey(p => p.Id);

            builder.Property(p => p.BatchNumber)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(p => p.UnitPrice)
                .HasColumnType("decimal(18,2)")
                .IsRequired();

            builder.Property(p => p.QuantityInStock)
                .IsRequired();

            builder.Property(p => p.ExpiryDate)
                .IsRequired();

            builder.HasIndex(p => p.MedicineId)
                .IsUnique();

            //builder.HasOne(p => p.Medicine)
            //    .WithMany()
            //    .HasForeignKey(p => p.MedicineId)
            //    .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(p => p.ExpiryDate);
            builder.HasIndex(p => new { p.MedicineId, p.BatchNumber }).IsUnique();
        }
    }
}