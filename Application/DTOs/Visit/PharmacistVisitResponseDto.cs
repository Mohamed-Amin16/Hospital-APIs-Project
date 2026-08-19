namespace Application.DTOs.Pharmacist
{
    public class PharmacistVisitResponseDto
    {
        public int VisitId { get; set; }
        public DateTime VisitDate { get; set; }
        public string PatientName { get; set; } = string.Empty;
        public string DoctorName { get; set; } = string.Empty;

        // صورة الروشتة الورقية (لو مرفوعة)
        public string? PrescriptionImageUrl { get; set; }

        // الروشتة الإلكترونية وأصنافها (لو موجودة)
        public PrescriptionDetailsForPharmacistDto? Prescription { get; set; }
    }

    public class PrescriptionDetailsForPharmacistDto
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public string Notes { get; set; } = string.Empty;
        public bool IsDispensed { get; set; }
        public DateTime? DispensedAt { get; set; }
        public List<PharmacistPrescriptionItemDto> Items { get; set; } = new();
    }

    public class PharmacistPrescriptionItemDto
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