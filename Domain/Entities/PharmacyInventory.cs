namespace Domain.Entities
{
    public class PharmacyInventory // مخزون الصيدلية 
    {
        public int Id { get; set; }

        public int MedicineId { get; set; }
        public Medicine Medicine { get; set; } = null!;

        public string BatchNumber { get; set; } = string.Empty; // رقم التشغيلة
        public int QuantityInStock { get; set; }               // الكمية المتاحة حالياً
        public decimal UnitPrice { get; set; }                 // سعر البيع للوحدة
        public DateTime ExpiryDate { get; set; }                // تاريخ الصلاحية
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}