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
        public int AppointmentId { get; set; }
        public string Diagnosis { get; set; }
        public string? PrescriptionPath { get; set; }
        public DateTime VisitDate { get; set; } = DateTime.Now;


        public Appointment Appointment { get; set; }

        //public ICollection<LabTest> LabTests { get; set; } = new HashSet<LabTest>();
        //public ICollection<RadiologyTest> RadiologyTests { get; set; } = new HashSet<RadiologyTest>();

    }
}
