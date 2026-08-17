using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations
{
    public class RadiologyRequestConfiguration : IEntityTypeConfiguration<RadiologyRequest>
    {
        public void Configure(EntityTypeBuilder<RadiologyRequest> builder)
        {
            builder.HasKey(r => r.Id);

            builder.Property(r => r.NotesFromDoctor)
                .HasMaxLength(500);

            builder.Property(r => r.ReportText)
                .HasMaxLength(2000);

            builder.Property(r => r.ImageUrl)
                .HasMaxLength(1000);

            builder.Property(r => r.Status)
                .HasConversion<int>()
                .IsRequired();

            builder.HasOne(r => r.Visit)
                .WithMany(v => v.RadiologyRequests)
                .HasForeignKey(r => r.VisitId)
                .OnDelete(DeleteBehavior.Cascade); 

            builder.HasOne(r => r.RadiologyTest)
                .WithMany(t => t.RadiologyRequests)
                .HasForeignKey(r => r.RadiologyTestId)
                .OnDelete(DeleteBehavior.Restrict);
            
            builder.Property(r => r.Price)
                    .HasColumnType("decimal(18,2)")
                    .IsRequired();

            builder.HasOne(r => r.PerformedByRadiologist)
                .WithMany(e => e.RadiologyRequests)
                .HasForeignKey(r => r.PerformedByRadiologistId)
                .OnDelete(DeleteBehavior.Restrict);

        }

    }
}