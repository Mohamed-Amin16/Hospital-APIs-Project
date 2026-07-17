namespace Application.DTOs.DoctorSchedule
{
    public class DoctorScheduleFilterDto
    {
        public int? DoctorId { get; set; }
        public DateOnly? SpecificDate { get; set; }
        public bool UpcomingOnly { get; set; } = false; 
    }
}