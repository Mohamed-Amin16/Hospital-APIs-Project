using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Lab
{
    public class CreateLabTestDto
    {
        public string Code { get; set; } = string.Empty;

        [Required]
        [StringLength(150)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string SampleType { get; set; } = string.Empty;

        [Range(0, 100000)]
        public decimal Price { get; set; }

        [StringLength(500)]
        public string Description { get; set; } = string.Empty;
    }

    public class LabTestDto : CreateLabTestDto
    {
        public int Id { get; set; }
        public bool IsActive { get; set; }
    }
    public class UpdateLabTestDto : CreateLabTestDto
    {
    }
}