using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.Patient
{
    public class UpdatePatientDto
    {
        public string FullName { get; set; }
        public string PhoneNumber { get; set; }
        public string? NationalId { get; set; }
        public DateTime? BirthDate { get; set; }

        public IFormFile? Picture { get; set; }

        public string? BloodType { get; set; }
        public string? ChronicDiseases { get; set; }
        public string? EmergencyContact { get; set; }
        public string? Notes { get; set; }
    }
}
