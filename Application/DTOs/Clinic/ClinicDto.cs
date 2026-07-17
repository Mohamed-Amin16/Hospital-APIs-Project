using Domain.Entities;

namespace Application.DTOs.Clinic
{
    public class ClinicDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Specialization { get; set; }
        public string? Location { get; set; }
        public string? PhoneExtension { get; set; }
        public decimal DefaultPrice { get; set; }
        public string? Picture { get; set; }
    }
}

