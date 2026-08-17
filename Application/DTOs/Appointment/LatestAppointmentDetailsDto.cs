namespace Application.DTOs.Appointment
{
    public class LatestAppointmentDetailsDto
    {
        public int AppointmentId { get; set; }
        public DateOnly AppointmentDate { get; set; }
        public TimeSpan ScheduledTime { get; set; }
        public TimeSpan ExpectedStartTime { get; set; }
        public string Status { get; set; }
        public string AppointmentState { get; set; }
        public string? PatientNotes { get; set; }

        public int DoctorId { get; set; }
        public string? DoctorName { get; set; }
        public string? ClinicName { get; set; }

    }
}