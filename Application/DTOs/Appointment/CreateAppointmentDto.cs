using Domain.Enums;

namespace Application.DTOs.Appointment
{
    public class CreateAppointmentDto
    {
        public int PatientId { get; set; }
        public int DoctorScheduleId { get; set; }
        public string? PatientNotes { get; set; }

        
    }
}