namespace Application.DTOs.DoctorSchedule
{
    public class DoctorDaySlotsDto
    {
        public int ScheduleId { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
    }
}