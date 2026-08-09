using Domain.Entities;
using Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations
{
    public class MedicineConfiguration : IEntityTypeConfiguration<Medicine>
    {
        public void Configure(EntityTypeBuilder<Medicine> builder)
        {
            builder.HasKey(m => m.Id);

            builder.Property(m => m.Name)
                .IsRequired()
                .HasMaxLength(150);

            builder.Property(m => m.ActiveIngredient)
                .HasMaxLength(150);
            builder.HasOne(m => m.PharmacyInventory)
               .WithOne(i => i.Medicine)
               .HasForeignKey<PharmacyInventory>(i => i.MedicineId)
               .OnDelete(DeleteBehavior.Cascade);

            // تخزين الـ Enum بنص صريح (String) في الداتا بيز لسهولة القراءة
            builder.Property(m => m.Form)
                .HasConversion(
                    f => f.ToString(),
                    f => (MedicineForm)Enum.Parse(typeof(MedicineForm), f))
                .HasMaxLength(30)
                .IsRequired();

            builder.HasIndex(m => m.Name);
        }
    }
}