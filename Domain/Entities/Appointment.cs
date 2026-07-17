using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Appointment
    {
        public int Id { get; set; }
        public int PatientId { get; set; }
        public Patient Patient { get; set; }

        public int DoctorId { get; set; }
        public Doctor Doctor { get; set; }

        public DateOnly AppointmentDate { get; set; }

        public TimeSpan ScheduledTime { get; set; }

        public TimeSpan ExpectedStartTime { get; set; }

        public TimeSpan? ActualStartTime { get; set; }
        public int QueueNumber { get; set; }

        public AppointmentStatus Status { get; set; } = 0;
        public string? PatientNotes { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public Visit? Visit { get; set; }

    }
}
