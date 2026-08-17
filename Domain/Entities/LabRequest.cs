using Domain.Enums;

namespace Domain.Entities
{
    public class LabRequest
    {
        public int Id { get; set; }

        public int VisitId { get; set; }
        public Visit Visit { get; set; } = null!;

        public int LabTestId { get; set; }
        public LabTest LabTest { get; set; } = null!;

        public string NotesFromDoctor { get; set; } = string.Empty;

        public LabRequestStatus Status { get; set; } = LabRequestStatus.Pending;
        public decimal Price { get; set; }
        public int? PerformedByLabTechnicianId { get; set; }
        public Employee? PerformedByLabTechnician { get; set; }

        public DateTime? PerformedAt { get; set; }
        public string ResultText { get; set; } = string.Empty;    
        public string AttachmentUrl { get; set; } = string.Empty; 
    }
}