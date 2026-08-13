namespace Application.DTOs.Lab
{
    public class PendingLabRequestDto
    {
        public int RequestId { get; set; }
        public int VisitId { get; set; }
        public string PatientName { get; set; } = string.Empty;
        public string DoctorName { get; set; } = string.Empty;
        public string TestName { get; set; } = string.Empty;
        public string SampleType { get; set; } = string.Empty;
        public string NotesFromDoctor { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateTime RequestedAt { get; set; }

        public string ResultText { get; set; } = string.Empty;
        public string AttachmentUrl { get; set; } = string.Empty;
    }
}