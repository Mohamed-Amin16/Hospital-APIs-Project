namespace Application.DTOs.Visit
{
    public class VisitDetailsDto
    {
        public int Id { get; set; }
        public int? AppointmentId { get; set; }
        public string PatientName { get; set; } = string.Empty;
        public string DoctorName { get; set; } = string.Empty;
        public string Diagnosis { get; set; } = string.Empty;

        public string? PrescriptionImageUrl { get; set; }
        public DateTime VisitDate { get; set; }

        public List<RadiologyRequestDto> RadiologyRequests { get; set; } = new();
        public List<LabRequestDto> LabRequests { get; set; } = new();
        public PrescriptionDetailsDto? Prescription { get; set; }
    }

    public class RadiologyRequestDto
    {
        public int Id { get; set; }
        public string TestName { get; set; } = string.Empty;
        public string TestCode { get; set; } = string.Empty;
        public string NotesFromDoctor { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string ReportText { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
    }

    public class LabRequestDto
    {
        public int Id { get; set; }
        public string TestName { get; set; } = string.Empty;
        public string TestCode { get; set; } = string.Empty;
        public string NotesFromDoctor { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string ResultText { get; set; } = string.Empty;
        public string AttachmentUrl { get; set; } = string.Empty;
    }

    public class PrescriptionDetailsDto
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public string Notes { get; set; } = string.Empty;
        public string? PrescriptionImageUrl { get; set; }
        public List<PrescriptionItemDto> Items { get; set; } = new();
    }

    public class PrescriptionItemDto
    {
        public int Id { get; set; }
        public string MedicineName { get; set; } = string.Empty;
        public string Dosage { get; set; } = string.Empty;
        public string Frequency { get; set; } = string.Empty;
        public string Duration { get; set; } = string.Empty;
        public string Instruction { get; set; } = string.Empty;
        public int Quantity { get; set; }
    }
}