namespace Application.DTOs.Radiology
{
    public class PatientRadiologyRequestsDto
    {
        public int RadiologyRequestId { get; set; }
        public string TestCode { get; set; } = string.Empty;
        public string TestName { get; set; } = string.Empty;
        public string ScanType { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string Status { get; set; } = string.Empty;

        public string ReportText { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;

        public string NotesFromDoctor { get; set; } = string.Empty;
        public DateTime VisitDate { get; set; }
    }
}