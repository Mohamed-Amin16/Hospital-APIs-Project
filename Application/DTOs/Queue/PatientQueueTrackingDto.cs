namespace Application.DTOs.Queue
{
    public class PatientQueueTrackingDto
    {
        public int AppointmentId { get; set; }
        public int QueueNumber { get; set; }
        public int QueuePosition { get; set; }
        public TimeSpan ExpectedStartTime { get; set; }
        public string Status { get; set; } = string.Empty;

        public int CurrentServingQueueNumber { get; set; }
        public int PatientsAheadCount { get; set; }

        // تفاصيل مواعيد الدكتور في المستشفى/العيادة
        public TimeSpan ScheduleStartTime { get; set; }
        public TimeSpan ScheduleEndTime { get; set; }

        // الوقت المتبقي بالدقائق أو بالساعة والدقيقة (عشان الموبايل يعمل العداد التنازلي)
        public double RemainingMinutes { get; set; }
        public bool IsTimePassed { get; set; } // عشان الواجهة تعرف لو وقته جه أو عداه فتوقف العداد
    }
}