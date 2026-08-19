using Domain.Enums;
using System;

namespace Application.DTOs.Appointment
{
    public class AppointmentDto
    {
        public int Id { get; set; }

        // Patient Details
        public int PatientId { get; set; }
        public string? PatientName { get; set; }

        // Doctor & Schedule Details
        public int DoctorScheduleId { get; set; }
        public int DoctorId { get; set; }
        public string? DoctorName { get; set; }

        public DateOnly AppointmentDate { get; set; }
        public DateTime ScheduledTime { get; set; }
        public DateTime ExpectedStartTime { get; set; }
        public DateTime? ActualStartTime { get; set; }
        public int QueueNumber { get; set; }
        public int QueuePosition { get; set; }

        public string Status { get; set; } = string.Empty;
        public string? PatientNotes { get; set; }
        public DateTime CreatedAt { get; set; }

        public string CreatedBy { get; set; } = string.Empty;
        public int? CreatedByEmployeeId { get; set; }
        public string? CreatedByEmployeeName { get; set; }
    }
}