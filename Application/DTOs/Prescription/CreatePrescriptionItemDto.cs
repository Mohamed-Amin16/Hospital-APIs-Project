using Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Prescription
{
    public class CreatePrescriptionItemDto
    {
        [Required]
        public int MedicineId { get; set; }

        [Required]
        public Dosage Dosage { get; set; }

        [Required]
        public Frequency Frequency { get; set; }

        [Required]
        public Duration Duration { get; set; }

        [Required]
        public Instruction Instruction { get; set; }

        [Required]
        [Range(1, int.MaxValue)]
        public int Quantity { get; set; } = 1;
    }
}