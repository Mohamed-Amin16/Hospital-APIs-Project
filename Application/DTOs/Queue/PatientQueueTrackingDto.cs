namespace Application.DTOs.Queue
{
    public class PatientQueueTrackingDto
    {
        public int AppointmentId { get; set; }
        public DateOnly AppointmentDate { get; set; }
        public int QueueNumber { get; set; }
        public int QueuePosition { get; set; }
        public DateTime ExpectedStartTime { get; set; }
        public string Status { get; set; } = string.Empty;

        public int CurrentServingQueueNumber { get; set; }
        public int PatientsAheadCount { get; set; }

        public DateTime ScheduleStartTime { get; set; }
        public DateTime ScheduleEndTime { get; set; }

        public double RemainingMinutes { get; set; }
        public bool IsTimePassed { get; set; } // عشان الواجهة تعرف لو وقته جه أو عداه فتوقف العداد
    }
}