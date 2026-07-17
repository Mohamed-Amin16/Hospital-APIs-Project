using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.Doctor
{
    public class DoctorDto
    {
        public int Id { get; set; }
        public string UserId { get; set; } = string.Empty;
        public int ClinicId { get; set; }
        public string? ClinicName { get; set; } 
        public string? Name { get; set; }
        public decimal? ConsultationFee { get; set; }
        public string? Bio { get; set; }
        public bool IsActive { get; set; }
        public string? SpecializationDetail { get; set; }

        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Picture { get; set; }
        public string? NationalId { get; set; }
    }
}
