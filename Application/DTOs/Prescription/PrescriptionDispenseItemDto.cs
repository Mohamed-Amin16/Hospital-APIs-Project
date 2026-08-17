namespace Application.DTOs
{
    public class PrescriptionDispenseItemDto
    {
        public int MedicineId { get; set; }
        public string MedicineName { get; set; } = string.Empty;
        public string ActiveIngredient { get; set; } = string.Empty;

        public int RequiredQuantity { get; set; }
        public string InstructionsSummary { get; set; } = string.Empty; 

        public bool IsAvailable { get; set; }
        public int AvailableQuantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalItemPrice => UnitPrice * RequiredQuantity;
    }

    public class PrescriptionDispenseDetailsDto
    {
        public int PrescriptionId { get; set; }
        public DateTime PrescriptionDate { get; set; }
        public bool IsDispensed { get; set; }
        public string Notes { get; set; } = string.Empty;

        public List<PrescriptionDispenseItemDto> Items { get; set; } = new();

        public decimal TotalPrescriptionPrice => Items.Sum(i => i.TotalItemPrice);

        public bool CanBeFullyDispensed => Items.All(i => i.IsAvailable);
    }
}