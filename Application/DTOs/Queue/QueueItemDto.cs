using Domain.Enums;

namespace Application.DTOs.Queue
{
    public class QueueItemDto
    {
        public int AppointmentId { get; set; }

        public int PatientId { get; set; }

        public string PatientName { get; set; } = string.Empty;

        public int BookingNumber { get; set; }

        public int QueuePosition { get; set; }

        public int PeopleBefore { get; set; }

        public TimeSpan ScheduledTime { get; set; }

        public TimeSpan ExpectedStartTime { get; set; }

        public TimeSpan? ActualStartTime { get; set; }

        public string Status{ get; set; }
    }
    public class QueueResponseDto
    {
        public int DoctorScheduleId { get; set; }

        public DateOnly Date { get; set; }

        public int? CurrentAppointmentId { get; set; }

        public List<QueueItemDto> Patients { get; set; } = new();
    }
}