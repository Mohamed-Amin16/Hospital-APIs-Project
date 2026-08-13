using Domain.Enums;
using System;

namespace Domain.Entities
{
    public class Appointment
    {
        public int Id { get; set; }

        public int PatientId { get; set; }
        public Patient Patient { get; set; } = null!;

        public int DoctorScheduleId { get; set; }
        public DoctorSchedule DoctorSchedule { get; set; } = null!;

        public DateOnly AppointmentDate { get; set; }
        public TimeSpan ScheduledTime { get; set; }
        public TimeSpan ExpectedStartTime { get; set; }
        public TimeSpan? ActualStartTime { get; set; }
        public int QueueNumber { get; set; }
        public int QueuePosition { get; set; }
        public int DelayCount { get; set; } = 0; // بيحسب كم مرة المريض ده اتأجل
        public AppointmentStatus Status { get; set; } = AppointmentStatus.Confirmed;
        public string? PatientNotes { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public CreatedByRole CreatedBy { get; set; } = CreatedByRole.Patient;
        public int? CreatedByEmployeeId { get; set; }
        public Employee? CreatedByEmployee { get; set; }

        public Visit? Visit { get; set; }
    }
}