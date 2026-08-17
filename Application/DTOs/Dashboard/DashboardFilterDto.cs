using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.Dashboard
{
    public class DashboardFilterDto
    {
        public DashboardPeriod? Period { get; set; } 
        public DateTime? FromDate { get; set; }    
        public DateTime? ToDate { get; set; }      
        public int? DoctorId { get; set; }
        public int? ClinicId { get; set; }
        public AppointmentStatus? Status { get; set; }
    }
}
