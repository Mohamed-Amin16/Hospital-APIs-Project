namespace Application.DTOs.Appointment
{
    public class LatestAppointmentDetailsDto
    {
        public int AppointmentId { get; set; }
        public DateOnly AppointmentDate { get; set; }
        public TimeSpan ScheduledTime { get; set; }
        public TimeSpan ExpectedStartTime { get; set; }
        public int QueueNumber { get; set; }
        public int QueuePosition { get; set; }
        public string Status { get; set; }
        public string AppointmentState { get; set; }
        public string? PatientNotes { get; set; }

        public int DoctorId { get; set; }
        public string? DoctorName { get; set; }
        
        public bool HasVisit { get; set; }
        public int? VisitId { get; set; }
        public string? Diagnosis { get; set; }
        public string? PrescriptionImageUrl { get; set; }
    }
}