using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Microsoft.AspNetCore.Http;

namespace Application.DTOs.Doctor
{
    public class UpdateDoctorDto
    {
        public decimal? ConsultationFee { get; set; }
        public string? Bio { get; set; }
        public string? SpecializationDetail { get; set; }
        public string? FullName { get; set; }
        public string? PhoneNumber { get; set; }
        public IFormFile? Picture { get; set; } 
    }
}