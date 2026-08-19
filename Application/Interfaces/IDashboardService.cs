using Application.DTOs.Dashboard;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface IDashboardService
    {
        Task<DashboardStatsDto> GetDashboardStatsAsync(DashboardFilterDto filter);
        Task<SystemOverviewStatsDto> GetSystemOverviewStatsAsync();

        Task<DepartmentDashboardDto> GetRadiologyDashboardAsync(DepartmentDashboardFilterDto filter);
        Task<DepartmentDashboardDto> GetLabDashboardAsync(DepartmentDashboardFilterDto filter);

        Task<DepartmentDashboardDto> GetPharmacyDashboardAsync(DepartmentDashboardFilterDto filter);
    }
}
