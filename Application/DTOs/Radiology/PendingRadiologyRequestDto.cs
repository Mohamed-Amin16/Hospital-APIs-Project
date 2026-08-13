using Microsoft.AspNetCore.Http;

namespace Application.DTOs.Radiology
{
    public class PendingRadiologyRequestDto
    {
        public int RequestId { get; set; }
        public int VisitId { get; set; }
        public string PatientName { get; set; } = string.Empty;
        public string DoctorName { get; set; } = string.Empty;
        public string TestName { get; set; } = string.Empty;
        public string ScanType { get; set; } = string.Empty;
        public string NotesFromDoctor { get; set; } = string.Empty;
        public DateTime RequestedAt { get; set; }
        public string Status { get; set; } = string.Empty;
        public string ReportText { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
    }

    public class SubmitRadiologyResultDto
    {
        public int PerformedByRadiologistId { get; set; }
        public string ReportText { get; set; } = string.Empty;

        public IFormFile? Image { get; set; }
    }
}