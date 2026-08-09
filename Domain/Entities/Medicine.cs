using Domain.Enums;

namespace Domain.Entities
{
    public class Medicine
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;            
        public string ActiveIngredient { get; set; } = string.Empty; // المادة الفعالة (مثال: Paracetamol)
        public MedicineForm Form { get; set; }                      // الشكل الصيدلي كـ Enum
        public bool IsActive { get; set; } = true;
        public PharmacyInventory? PharmacyInventory { get; set; }
        public ICollection<PrescriptionItem> PrescriptionItems { get; set; } = new List<PrescriptionItem>();
    }
}