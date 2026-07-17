using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Doctor
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public int ClinicId { get; set; }
        public string? Name { get; set; }
        public decimal? ConsultationFee { get; set; }
        public string? Bio { get; set; }
        public bool IsActive { get; set; }
        public string? SpecializationDetail { get; set; }

        public User User { get; set; }
        public Clinic Clinic { get; set; }
        public ICollection<DoctorSchedule> Schedules { get; set; } = new List<DoctorSchedule>();

        public ICollection<Appointment> Appointments { get; set; } = new HashSet<Appointment>();
    }
}
