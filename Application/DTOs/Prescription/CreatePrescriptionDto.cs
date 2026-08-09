using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Prescription
{
    public class CreatePrescriptionDto
    {
        [Required]
        public int VisitId { get; set; }

        public string Notes { get; set; } = string.Empty;

        [Required]
        [MinLength(1)]
        public List<CreatePrescriptionItemDto> Items { get; set; } = new();
    }
    public class UpdatePrescriptionDto
    {
        public string Notes { get; set; } = string.Empty;
        public List<CreatePrescriptionItemDto> Items { get; set; } = new();
    }
}