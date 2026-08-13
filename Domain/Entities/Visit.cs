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
        public int PatientId { get; set; }
        public Patient Patient { get; set; } = null!;
        public string PatientName { get; set; }
        
        public string DoctorName { get; set; }
        public string? Diagnosis { get; set; }
        
        public int? AppointmentId { get; set; }
        public Appointment? Appointment { get; set; }

        public DateTime VisitDate { get; set; } = DateTime.UtcNow;

        public string? PrescriptionImageUrl { get; set; }
        public Prescription? Prescription { get; set; }
        public ICollection<RadiologyRequest> RadiologyRequests { get; set; } = new List<RadiologyRequest>();
        public ICollection<LabRequest> LabRequests { get; set; } = new List<LabRequest>();

    }
}
