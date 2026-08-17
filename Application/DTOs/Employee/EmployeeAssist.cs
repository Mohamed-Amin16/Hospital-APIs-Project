using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.Employee
{
    public class EmployeeAssist
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public string? Name { get; set; }    
        public DateTime? HireDate { get; set; }
        public decimal? Salary { get; set; }
        public bool IsActive { get; set; }
    }
}
