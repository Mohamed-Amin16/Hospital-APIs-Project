using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Clinic
{
    public class CreateClinicDto
    {
        [Required]
        public string Name { get; set; } = string.Empty;

        public string? Specialization { get; set; }

        public string? Location { get; set; }

        public string? PhoneExtension { get; set; }

        [Required]
        [Range(0, double.MaxValue, ErrorMessage = "Price must be a positive number")]
        public decimal DefaultPrice { get; set; }
        public IFormFile? Picture { get; set; }
    }
}
