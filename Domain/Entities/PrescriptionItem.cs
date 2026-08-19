using Domain.Enums;

namespace Domain.Entities
{
    public class PrescriptionItem
    {
        public int Id { get; set; }

        public int PrescriptionId { get; set; }
        public Prescription Prescription { get; set; } = null!;

        public int MedicineId { get; set; }
        public Medicine Medicine { get; set; } = null!;

        public Dosage Dosage { get; set; }                   // الجرعة كـ Enum
        public Frequency Frequency { get; set; }             // التكرار كـ Enum
        public Duration Duration { get; set; }               // المدة كـ Enum
        public Instruction Instruction { get; set; }         // التعليمات كـ Enum
        public int Quantity { get; set; } = 1;               // عدد العلب

        public decimal UnitPrice { get; set; }
        public decimal TotalPrice => Quantity * UnitPrice;
    }
}