using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.DoctorSchedule
{
    public class CreateDoctorScheduleDto
    {
        [Required]
        public int DoctorId { get; set; }

        [Required]
        public DateOnly ScheduleDate { get; set; }

        [Required]
        public TimeSpan StartTime { get; set; } 

        [Required]
        public TimeSpan EndTime { get; set; } 

        [Required]
        [Range(5, 120, ErrorMessage = "Slot duration must be between 5 and 120 minutes.")]
        public int SlotDuration { get; set; } 
    }
}