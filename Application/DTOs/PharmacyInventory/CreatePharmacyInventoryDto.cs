using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.PharmacyInventory
{
    public class CreatePharmacyInventoryDto
    {
        [Required]
        public int MedicineId { get; set; }

        [Required]
        public string BatchNumber { get; set; } = string.Empty;

        [Required]
        [Range(0, double.MaxValue)]
        public int QuantityInStock { get; set; }

        [Required]
        [Range(0, int.MaxValue)]
        public decimal UnitPrice { get; set; }

        [Required]
        public DateTime ExpiryDate { get; set; }
    }
    public class UpdatePharmacyInventoryDto
    {
        [Required]
        public string BatchNumber { get; set; } = string.Empty;

        [Required]
        [Range(0, int.MaxValue)]
        public int QuantityInStock { get; set; }

        [Required]
        [Range(0.01, double.MaxValue)]
        public decimal UnitPrice { get; set; }

        [Required]
        public DateTime ExpiryDate { get; set; }
    }
}