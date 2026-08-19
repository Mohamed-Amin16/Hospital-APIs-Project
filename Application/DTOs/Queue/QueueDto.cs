using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.Queue
{
    public class QueueDto
    {
        public int AppointmentId { get; set; }
        public int QueueNumber { get; set; }         // رقم التذكرة الثابت
        public int QueuePosition { get; set; }       // الترتيب الحالي في الطابور
        public string PatientName { get; set; }      // اسم المريض
        public string PatientPhoneNumber { get; set; }// رقم المريض (لو حابب يناديه)
        public DateTime ExpectedStartTime { get; set; }// الوقت المتوقع لدخوله
        public DateTime? ActualStartTime { get; set; } // وقت دخوله الفعلي (لو دخل)
        public string Status { get; set; }           // الحالة (Confirmed, Completed...)
    }
}
