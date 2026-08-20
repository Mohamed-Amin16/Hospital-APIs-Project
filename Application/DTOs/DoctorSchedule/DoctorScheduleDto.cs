using Domain.Enums;

namespace Application.DTOs.DoctorSchedule
{
    public class DoctorScheduleDto
    {
        public int Id { get; set; }
        public int DoctorId { get; set; }
        public string? DoctorName { get; set; } 
        public string DayName { get; set; } = string.Empty;
        public DateOnly ScheduleDate { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public int SlotDuration { get; set; }
        public int MaxPatients { get; set; }
        public bool IsActive { get; set; }
        public ScheduleStatus Status { get; set; }
    }
}