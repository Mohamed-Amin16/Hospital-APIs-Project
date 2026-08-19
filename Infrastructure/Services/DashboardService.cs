using Application.DTOs.Dashboard;
using Application.Interfaces;
using Domain.Enums;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Infrastructure.Services
{
    public class DashboardService:IDashboardService
    {
        private readonly ApplicationDbContext _context;

        public DashboardService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<DashboardStatsDto> GetDashboardStatsAsync(DashboardFilterDto filter)
        {
            DateOnly? startDate = filter.FromDate.HasValue ? DateOnly.FromDateTime(filter.FromDate.Value) : null;
            DateOnly? endDate = filter.ToDate.HasValue ? DateOnly.FromDateTime(filter.ToDate.Value) : null;

            var today = DateOnly.FromDateTime(DateTime.Today);

            if (filter.Period.HasValue)
            {
                switch (filter.Period.Value)
                {
                    case DashboardPeriod.Today:
                        startDate = today;
                        endDate = today;
                        break;

                    case DashboardPeriod.ThisWeek:
                        var diff = (7 + (today.DayOfWeek - DayOfWeek.Saturday)) % 7;
                        startDate = today.AddDays(-diff);
                        endDate = startDate.Value.AddDays(6);
                        break;

                    case DashboardPeriod.ThisMonth:
                        startDate = new DateOnly(today.Year, today.Month, 1);
                        endDate = startDate.Value.AddMonths(1).AddDays(-1);
                        break;

                    case DashboardPeriod.ThisYear:
                        startDate = new DateOnly(today.Year, 1, 1);
                        endDate = new DateOnly(today.Year, 12, 31);
                        break;
                }
            }

            var query = _context.Appointments
                .Include(a => a.Visit)
                .Include(a => a.DoctorSchedule)
                    .ThenInclude(ds => ds.Doctor)
                        .ThenInclude(ds => ds.Clinic)
                .AsQueryable();

            if (startDate.HasValue)
                query = query.Where(a => a.AppointmentDate >= startDate.Value);

            if (endDate.HasValue)
                query = query.Where(a => a.AppointmentDate <= endDate.Value);

            if (filter.DoctorId.HasValue)
                query = query.Where(a => a.DoctorSchedule.DoctorId == filter.DoctorId.Value);

            if (filter.ClinicId.HasValue)
                query = query.Where(a => a.DoctorSchedule.Doctor.ClinicId == filter.ClinicId.Value);

            if (filter.Status.HasValue)
                query = query.Where(a => a.Status == filter.Status.Value);

            var stats = new DashboardStatsDto
            {
                TotalAppointments = await query.CountAsync(),

                UniquePatientsCount = await query.Select(a => a.PatientId).Distinct().CountAsync(),

                CompletedVisits = await query.Where(a => a.Visit != null).CountAsync(),

                PendingAppointments = await query.Where(a => a.Visit == null && a.Status == AppointmentStatus.Confirmed).CountAsync(),

                TotalRevenue = await query.Where(a => a.Visit != null).SumAsync(a => a.Price)
            };

            return stats;
        }
        public async Task<SystemOverviewStatsDto> GetSystemOverviewStatsAsync()
        {
            int totalUsers = await _context.Users.CountAsync();
            int totalPatients = await _context.Patients.CountAsync();
            int totalClinics = await _context.Clinics.CountAsync();

            int totalDoctors = await _context.Doctors.CountAsync();

            int totalEmployees = await _context.Employees.CountAsync();

            // 5. حساب عدد الموظفين في كل JobTitle (Role)
            // بنعمل GroupBy على حقل الـ JobTitle ونحسب العدد لكل مجموعة
            var employeesByRole = await _context.Employees
                .Where(e => !string.IsNullOrEmpty(e.JobTitle))
                .GroupBy(e => e.JobTitle)
                .Select(g => new { JobTitle = g.Key!, Count = g.Count() })
                .ToDictionaryAsync(x => x.JobTitle, x => x.Count);

            return new SystemOverviewStatsDto
            {
                TotalUsers = totalUsers,
                TotalPatients = totalPatients,
                TotalClinics = totalClinics,
                TotalDoctors = totalDoctors,
                TotalEmployees = totalEmployees,
                EmployeesByRole = employeesByRole
            };
        }


        public async Task<DepartmentDashboardDto> GetRadiologyDashboardAsync(DepartmentDashboardFilterDto filter)
        {
            var (startDate, endDate) = GetDateRange(filter);

            var query = _context.RadiologyRequests
                .Include(r => r.Visit)
                .Include(r => r.PerformedByRadiologist)
                    .ThenInclude(e => e.User)
                .AsQueryable();

            if (startDate.HasValue)
                query = query.Where(r => r.PerformedAt >= startDate.Value || r.Visit.VisitDate >= startDate.Value);

            if (endDate.HasValue)
                query = query.Where(r => r.PerformedAt <= endDate.Value || r.Visit.VisitDate <= endDate.Value);

            var totalRequests = await query.CountAsync();

            var pendingRequests = await query.CountAsync(r => r.Status == RadiologyRequestStatus.Pending);
            
            var completedRequests = await query.CountAsync(r => r.Status == RadiologyRequestStatus.Completed);

            var totalRevenue = await query
                .Where(r => r.Status == RadiologyRequestStatus.Completed)
                .SumAsync(r => (decimal?)r.Price) ?? 0;

            var techniciansStats = await _context.Employees
                .Include(e => e.User)
                .Where(e => e.User != null && _context.UserRoles
                    .Where(ur => _context.Roles.Any(ro => ro.Id == ur.RoleId && ro.Name == "Radiologist"))
                    .Any(ur => ur.UserId == e.UserId))
                .Select(e => new DepartmentEmployeeStatDto
                {
                    EmployeeId = e.Id,
                    EmployeeName = e.User != null ? (e.User.FullName) : "Unknown",
                    JobTitle = e.JobTitle ?? "Radiologist",
                    CompletedTasksCount = e.RadiologyRequests
                        .Count(r => r.Status == RadiologyRequestStatus.Completed)
                })
                .ToListAsync();

            return new DepartmentDashboardDto
            {
                TotalRequests = totalRequests,
                PendingRequests = pendingRequests,
                CompletedRequests = completedRequests,
                TotalRevenue = totalRevenue,
                TotalTechniciansCount = techniciansStats.Count,
                Technicians = techniciansStats
            };
        }
        public async Task<DepartmentDashboardDto> GetLabDashboardAsync(DepartmentDashboardFilterDto filter)
        {
            var (startDate, endDate) = GetDateRange(filter);

            var query = _context.LabRequest
                .Include(l => l.Visit)
                .Include(l => l.PerformedByLabTechnician)
                    .ThenInclude(e => e.User)
                .AsQueryable();

            if (startDate.HasValue)
                query = query.Where(l => l.PerformedAt >= startDate.Value || l.Visit.VisitDate >= startDate.Value);

            if (endDate.HasValue)
                query = query.Where(l => l.PerformedAt <= endDate.Value || l.Visit.VisitDate <= endDate.Value);

            var totalRequests = await query.CountAsync();
            var pendingRequests = await query.CountAsync(l => l.Status == LabRequestStatus.Pending);
            var completedRequests = await query.CountAsync(l => l.Status == LabRequestStatus.Completed);

            var totalRevenue = await query
                .Where(l => l.Status == LabRequestStatus.Completed)
                .SumAsync(l => (decimal?)l.Price) ?? 0;

            var techniciansStats = await _context.Employees
                .Include(e => e.User)
                .Where(e => e.User != null && _context.UserRoles
                    .Where(ur => _context.Roles.Any(ro => ro.Id == ur.RoleId && ro.Name == "LabTechnician"))
                    .Any(ur => ur.UserId == e.UserId))
                .Select(e => new DepartmentEmployeeStatDto
                {
                    EmployeeId = e.Id,
                    EmployeeName = e.User != null ? (e.User.FullName) : "Unknown",
                    JobTitle = e.JobTitle ?? "Lab Technician",
                    CompletedTasksCount = e.LabRequests
                        .Count(l => l.Status == LabRequestStatus.Completed)
                })
                .ToListAsync();

            return new DepartmentDashboardDto
            {
                TotalRequests = totalRequests,
                PendingRequests = pendingRequests,
                CompletedRequests = completedRequests,
                TotalRevenue = totalRevenue,
                TotalTechniciansCount = techniciansStats.Count,
                Technicians = techniciansStats
            };
        }

        public async Task<DepartmentDashboardDto> GetPharmacyDashboardAsync(DepartmentDashboardFilterDto filter)
        {
            var (startDate, endDate) = GetDateRange(filter);

            var query = _context.Prescriptions
                .Include(p => p.PrescriptionItems)
                .Include(p => p.Visit)
                .AsQueryable();

            // الفلترة بناءً على تاريخ الروشتة أو تاريخ الصرف
            if (startDate.HasValue)
                query = query.Where(p => p.Date >= startDate.Value || (p.DispensedAt.HasValue && p.DispensedAt.Value >= startDate.Value));

            if (endDate.HasValue)
                query = query.Where(p => p.Date <= endDate.Value || (p.DispensedAt.HasValue && p.DispensedAt.Value <= endDate.Value));

            var totalRequests = await query.CountAsync(); // إجمالي الروشتات
            var pendingRequests = await query.CountAsync(p => !p.IsDispensed); // غير المصروفة
            var completedRequests = await query.CountAsync(p => p.IsDispensed); // المصروفة

            // إجمالي الدخل = مجموع (الكمية × السعر) لكل الأدوية في الروشتات المصروفة فقط
            var totalRevenue = await query
                .Where(p => p.IsDispensed)
                .SelectMany(p => p.PrescriptionItems)
                .SumAsync(pi => (decimal?)(pi.Quantity * pi.UnitPrice)) ?? 0;

            // إذا أردت جلب إحصائيات الصيادلة (إذا كان لديك جدول أو دور للصيادلة مشابه للـ Lab/Radiology)
            // يمكنك تركها فارغة أو جلبهم بنفس طريقة الـ Radiologists
            var pharmacistsStats = await _context.Employees
                .Include(e => e.User)
                .Where(e => e.User != null && _context.UserRoles
                    .Where(ur => _context.Roles.Any(ro => ro.Id == ur.RoleId && ro.Name == "Pharmacist"))
                    .Any(ur => ur.UserId == e.UserId))
                .Select(e => new DepartmentEmployeeStatDto
                {
                    EmployeeId = e.Id,
                    EmployeeName = e.User != null ? e.User.FullName : "Unknown",
                    JobTitle = e.JobTitle ?? "Pharmacist",
                    CompletedTasksCount = 0 
                })
                .ToListAsync();

            return new DepartmentDashboardDto
            {
                TotalRequests = totalRequests,         
                PendingRequests = pendingRequests,     
                CompletedRequests = completedRequests, 
                TotalRevenue = totalRevenue,           
                TotalTechniciansCount = pharmacistsStats.Count,
                Technicians = pharmacistsStats
            };
        }
        private (DateTime? StartDate, DateTime? EndDate) GetDateRange(DepartmentDashboardFilterDto filter)
        {
            DateTime? startDate = filter.FromDate;
            DateTime? endDate = filter.ToDate;

            var today = DateTime.Today;

            if (filter.Period.HasValue)
            {
                switch (filter.Period.Value)
                {
                    case DashboardPeriod.Today:
                        startDate = today;
                        endDate = today.AddDays(1).AddTicks(-1);
                        break;

                    case DashboardPeriod.ThisWeek:
                        var diff = (7 + (today.DayOfWeek - DayOfWeek.Saturday)) % 7;
                        startDate = today.AddDays(-diff);
                        endDate = startDate.Value.AddDays(7).AddTicks(-1);
                        break;

                    case DashboardPeriod.ThisMonth:
                        startDate = new DateTime(today.Year, today.Month, 1);
                        endDate = startDate.Value.AddMonths(1).AddTicks(-1);
                        break;

                    case DashboardPeriod.ThisYear:
                        startDate = new DateTime(today.Year, 1, 1);
                        endDate = new DateTime(today.Year, 12, 31, 23, 59, 59);
                        break;
                }
            }
            else
            {
                if (endDate.HasValue)
                {
                    endDate = endDate.Value.Date.AddDays(1).AddTicks(-1);
                }
            }

            return (startDate, endDate);
        }
   
    }
}