using Domain.Entities;
using Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations
{
    public class LabRequestConfiguration : IEntityTypeConfiguration<LabRequest>
    {
        public void Configure(EntityTypeBuilder<LabRequest> builder)
        {
            builder.HasKey(r => r.Id);

            builder.Property(r => r.Status)
                .HasConversion(
                    s => s.ToString(),
                    s => (LabRequestStatus)Enum.Parse(typeof(LabRequestStatus), s))
                .HasMaxLength(20)
                .IsRequired();

            builder.Property(r => r.NotesFromDoctor)
                .HasMaxLength(500);

            builder.Property(r => r.ResultText)
                .HasMaxLength(2000);

            builder.Property(r => r.AttachmentUrl)
                .HasMaxLength(500);

            builder.HasOne(r => r.Visit)
                .WithMany(v => v.LabRequests)
                .HasForeignKey(r => r.VisitId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(r => r.LabTest)
                .WithMany(t => t.LabRequests)
                .HasForeignKey(r => r.LabTestId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Property(r => r.Price)
                .HasColumnType("decimal(18,2)")
                .IsRequired();

            builder.HasOne(r => r.PerformedByLabTechnician)
                .WithMany(e => e.LabRequests)
                .HasForeignKey(r => r.PerformedByLabTechnicianId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}