namespace Application.DTOs.Prescription
{
    public class PatientPrescriptionDetailsDto
    {
        public int VisitId { get; set; }
        public DateTime VisitDate { get; set; }
        public string DoctorName { get; set; } = string.Empty;
        public string? Diagnosis { get; set; }

        public string? PrescriptionImageUrl { get; set; }

        public int? PrescriptionId { get; set; }
        public string PrescriptionNotes { get; set; } = string.Empty;
        public List<PrescriptionItemDto> PrescriptionItems { get; set; } = new List<PrescriptionItemDto>();
    }

    public class PrescriptionItemDto
    {
        public string MedicineName { get; set; } = string.Empty;
        public string ActiveIngredient { get; set; } = string.Empty;
        public string Form { get; set; } = string.Empty; 
        public string Dosage { get; set; } = string.Empty;
        public string Frequency { get; set; } = string.Empty;
        public string Duration { get; set; } = string.Empty;
        public string Instruction { get; set; } = string.Empty;
        public int Quantity { get; set; }
    }
}