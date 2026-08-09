using Domain.Enums;

namespace Application.DTOs.Prescription
{
    public class PrescriptionItemResponseDto
    {
        public int Id { get; set; }
        public int MedicineId { get; set; }
        public string MedicineName { get; set; } = string.Empty;
        public Dosage Dosage { get; set; }
        public Frequency Frequency { get; set; }
        public Duration Duration { get; set; }
        public Instruction Instruction { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalPrice => Quantity * UnitPrice;
    }
}