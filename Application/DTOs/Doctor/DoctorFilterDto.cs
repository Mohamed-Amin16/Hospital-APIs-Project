using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.Doctor
{
    public class DoctorFilterDto
    {
        public string? Name { get; set; }
        public int? ClinicId { get; set; }
        public bool? IsActive { get; set; }
    }
}
