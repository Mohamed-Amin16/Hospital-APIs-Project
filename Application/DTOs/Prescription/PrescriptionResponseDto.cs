namespace Application.DTOs.Prescription
{
    public class PrescriptionResponseDto
    {
        public int Id { get; set; }
        public int VisitId { get; set; }
        public string PatientName { get; set; } = string.Empty;
        public string DoctorName { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public string Notes { get; set; } = string.Empty;
        public decimal TotalAmount { get; set; }
        public List<PrescriptionItemResponseDto> Items { get; set; } = new();
    }
}