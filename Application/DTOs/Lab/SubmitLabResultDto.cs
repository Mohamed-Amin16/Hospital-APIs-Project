using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Lab
{
    public class SubmitLabResultDto
    {
        [Required]
        [StringLength(2000)]
        public string ResultText { get; set; } = string.Empty;

        [Required]
        public int PerformedByLabTechnicianId { get; set; }

        public IFormFile? Attachment { get; set; }
    }
}
