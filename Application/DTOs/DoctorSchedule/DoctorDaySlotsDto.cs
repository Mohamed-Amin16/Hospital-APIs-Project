namespace Application.DTOs.DoctorSchedule
{
    public class DoctorDaySlotsDto
    {
        public int ScheduleId { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
    }
}