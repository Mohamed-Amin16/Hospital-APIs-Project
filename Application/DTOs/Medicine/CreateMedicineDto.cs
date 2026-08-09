using Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Medicine
{
    public class CreateMedicineDto
    {
        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        public string ActiveIngredient { get; set; } = string.Empty;

        [Required]
        public MedicineForm Form { get; set; }

        public bool IsActive { get; set; } = true;
    }
}