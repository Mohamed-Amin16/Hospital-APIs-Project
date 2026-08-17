using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.Dashboard
{
        public class DepartmentEmployeeStatDto
        {
            public int EmployeeId { get; set; }
            public string EmployeeName { get; set; } = string.Empty; 
            public string? JobTitle { get; set; }
            public int CompletedTasksCount { get; set; }
        }

        public class DepartmentDashboardDto
        {
            public int TotalRequests { get; set; } 
            public int PendingRequests { get; set; } 
            public int CompletedRequests { get; set; } 
            public int CancelledOrOtherRequests { get; set; }
            public decimal TotalRevenue { get; set; }       

            public int TotalTechniciansCount { get; set; }  
            public List<DepartmentEmployeeStatDto> Technicians { get; set; } = new List<DepartmentEmployeeStatDto>(); // أسماء الموظفين وإحصائياتهم
        }
    }
