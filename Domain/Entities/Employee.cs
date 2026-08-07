using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Employee
    {

        public int Id { get; set; }
        public string UserId { get; set; }
        public string? JobTitle { get; set; }
        public DateTime? HireDate { get; set; }
        public decimal? Salary { get; set; }
        public bool IsActive { get; set; }
        public User User { get; set; }

        public ICollection<Appointment> CreatedAppointments { get; set; } = new List<Appointment>();
    }
}
