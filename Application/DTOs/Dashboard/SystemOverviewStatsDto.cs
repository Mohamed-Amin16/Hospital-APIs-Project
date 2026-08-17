using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.Dashboard
{
    public class SystemOverviewStatsDto
    {
        public int TotalUsers { get; set; }
        public int TotalPatients { get; set; }
        public int TotalClinics { get; set; }     
        public int TotalDoctors { get; set; }     
        public int TotalEmployees { get; set; }   

        public Dictionary<string, int> EmployeesByRole { get; set; } = new Dictionary<string, int>();
    }
}
