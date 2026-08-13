namespace Application.DTOs.Radiology
{
    public class RadiologistVisitResponseDto
    {
        public int VisitId { get; set; }
        public DateTime VisitDate { get; set; }
        public string PatientName { get; set; } = string.Empty;
        public string DoctorName { get; set; } = string.Empty;

        public List<RadiologistRequestItemDto> RadiologyRequests { get; set; } = new();
    }

    public class RadiologistRequestItemDto
    {
        public int RequestId { get; set; }
        public string TestName { get; set; } = string.Empty;
        public string ScanType { get; set; } = string.Empty;
        public string NotesFromDoctor { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty; // Pending, Completed, etc.
        public string ReportText { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
    }
}

// --- DTOs الخاصة بموظف التحاليل ---
namespace Application.DTOs.LabTechnician
{
    public class LabTechVisitResponseDto
    {
        public int VisitId { get; set; }
        public DateTime VisitDate { get; set; }
        public string PatientName { get; set; } = string.Empty;
        public string DoctorName { get; set; } = string.Empty;

        public List<LabTechRequestItemDto> LabRequests { get; set; } = new();
    }

    public class LabTechRequestItemDto
    {
        public int RequestId { get; set; }
        public string TestName { get; set; } = string.Empty;
        public string SampleType { get; set; } = string.Empty;
        public string NotesFromDoctor { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string ResultText { get; set; } = string.Empty;
        public string AttachmentUrl { get; set; } = string.Empty;
    }
}