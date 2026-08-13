namespace Application.DTOs.Visit
{
    public class ComprehensiveVisitResponseDto
    {
        public int VisitId { get; set; }
        public int? AppointmentId { get; set; }
        public DateTime VisitDate { get; set; }
        public string PatientName { get; set; } = string.Empty;
        public string DoctorName { get; set; } = string.Empty;
        public string Diagnosis { get; set; } = string.Empty;
        public string? PrescriptionImageUrl { get; set; }

        // قسم الصيدلية والروشتات
        public ComprehensivePrescriptionDto? Prescription { get; set; }

        // قسم الأشعة
        public List<ComprehensiveRadiologyDto> RadiologyRequests { get; set; } = new();

        // قسم التحاليل
        public List<ComprehensiveLabDto> LabRequests { get; set; } = new();
    }

    public class ComprehensivePrescriptionDto
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public string Notes { get; set; } = string.Empty;
        public decimal TotalAmount { get; set; }
        public List<ComprehensivePrescriptionItemDto> Items { get; set; } = new();
    }

    public class ComprehensivePrescriptionItemDto
    {
        public int Id { get; set; }
        public string MedicineName { get; set; } = string.Empty;
        public string Dosage { get; set; } = string.Empty;
        public string Frequency { get; set; } = string.Empty;
        public string Duration { get; set; } = string.Empty;
        public string Instruction { get; set; } = string.Empty;
        public int Quantity { get; set; }
    }

    public class ComprehensiveRadiologyDto
    {
        public int RequestId { get; set; }
        public string TestName { get; set; } = string.Empty;
        public string ScanType { get; set; } = string.Empty;
        public string NotesFromDoctor { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string ReportText { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
    }

    public class ComprehensiveLabDto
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