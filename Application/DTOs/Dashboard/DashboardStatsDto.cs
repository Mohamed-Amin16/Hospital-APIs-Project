using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.Dashboard
{
    public class DashboardStatsDto
    {
        public int TotalAppointments { get; set; } // إجمالي الحجوزات
        public int CompletedVisits { get; set; }   // عدد اللي عملوا زيارة
        public decimal TotalRevenue { get; set; }   // إجمالي الفلوس (Price)
        public int PendingAppointments { get; set; } // الحجوزات اللي لسه مجاتش
        public int UniquePatientsCount { get; set; }
    }
}
