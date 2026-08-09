using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Lab
{
    public class CreateLabRequestDto
    {
        [Required]
        public int VisitId { get; set; }

        [Required]
        public int LabTestId { get; set; }

        [StringLength(500)]
        public string NotesFromDoctor { get; set; } = string.Empty;
    }
}