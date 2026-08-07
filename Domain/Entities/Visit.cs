using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Visit
    {
        public int Id { get; set; }

        public string PatientName { get; set; }
        
        public string DoctorName { get; set; }
        public string Diagnosis { get; set; }
        
        public int? AppointmentId { get; set; }
        public Appointment? Appointment { get; set; }

        public DateTime VisitDate { get; set; } = DateTime.UtcNow;
        
        public ICollection<RadiologyRequest> RadiologyRequests { get; set; } = new List<RadiologyRequest>();
    }
}
