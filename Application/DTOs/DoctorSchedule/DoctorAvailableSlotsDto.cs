using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.DoctorSchedule
{
    public class DoctorAvailableSlotsDto
    {
        public int ScheduleId { get; set; }
        public DateOnly ScheduleDate { get; set; }
    }
}
