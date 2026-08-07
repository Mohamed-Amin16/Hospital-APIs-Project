using Domain.Enums;
using System;

namespace Application.DTOs.Appointment
{
    public class AppointmentSpecParams
    {
        public int? DoctorId { get; set; }
        public int? PatientId { get; set; }
        public int? DoctorScheduleId { get; set; }
        public DateOnly? AppointmentDate { get; set; }
        public AppointmentStatus? Status { get; set; }

        private const int MaxPageSize = 50;
        public int PageIndex { get; set; } = 1;

        private int _pageSize = 10;
        public int PageSize
        {
            get => _pageSize;
            set => _pageSize = (value > MaxPageSize) ? MaxPageSize : value;
        }
    }
}