using Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Appointment
{
    public class CreateAppointmentByEmployeeDto
    {
        [Required(ErrorMessage = "Patient name is required.")]
        public string PatientName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Phone number is required.")]
        [Phone(ErrorMessage = "Invalid phone number format.")]
        public string PatientPhoneNumber { get; set; } = string.Empty;

        [Required]
        public int DoctorScheduleId { get; set; }

        public string? PatientNotes { get; set; }

        [Required]
        public int CreatedByEmployeeId { get; set; }
    }
}