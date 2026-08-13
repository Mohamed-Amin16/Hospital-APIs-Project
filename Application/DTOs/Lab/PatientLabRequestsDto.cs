namespace Application.DTOs.Lab
{
    public class PatientLabRequestsDto
    {
        public int LabRequestId { get; set; }
        public string TestCode { get; set; } = string.Empty;
        public string TestName { get; set; } = string.Empty;
        public string SampleType { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string Status { get; set; } = string.Empty;

        public string ResultText { get; set; } = string.Empty;
        public string AttachmentUrl { get; set; } = string.Empty;

        public string NotesFromDoctor { get; set; } = string.Empty;
        public DateTime VisitDate { get; set; }
    }
}