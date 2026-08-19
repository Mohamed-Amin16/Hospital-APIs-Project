using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.DoctorSchedule
{
    public class UpdateDoctorScheduleDto
    {
        [Required]
        public DateOnly ScheduleDate { get; set; }

        [Required]
        public DateTime StartTime { get; set; }

        [Required]
        public DateTime EndTime { get; set; }

        [Required]
        [Range(1, 120, ErrorMessage = "Slot duration must be between 5 and 120 minutes.")]
        public int SlotDuration { get; set; }

        public bool IsActive { get; set; }
    }
}