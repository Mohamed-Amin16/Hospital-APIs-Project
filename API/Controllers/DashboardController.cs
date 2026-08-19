using Application.DTOs.Dashboard;
using Application.Interfaces;
using Application.Interfaces.Services;
using Domain.Common;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DashboardController : ControllerBase
    {
        private readonly IDashboardService _dashboardService;

        public DashboardController(IDashboardService dashboardService)
        {
            _dashboardService = dashboardService;
        }

        [HttpGet("stats")]
        [ProducesResponseType(typeof(ApiResponse<DashboardStatsDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<DashboardStatsDto>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse<DashboardStatsDto>>> GetStats([FromQuery] DashboardFilterDto filter)
        {
            try
            {
                var stats = await _dashboardService.GetDashboardStatsAsync(filter);

                var response = new ApiResponse<DashboardStatsDto>(
                    data: stats,
                    message: "Dashboard statistics retrieved successfully.",
                    statusCode: 200,
                    isSuccess: true
                );

                return Ok(response);
            }
            catch (Exception ex)
            {
                var errorResponse = new ApiResponse<DashboardStatsDto>(
                    message: "An error occurred while retrieving dashboard statistics: " + ex.Message,
                    statusCode: 500,
                    isSuccess: false
                );

                return StatusCode(500, errorResponse);
            }
        }

        [HttpGet("overview")]
        [ProducesResponseType(typeof(ApiResponse<SystemOverviewStatsDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<SystemOverviewStatsDto>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse<SystemOverviewStatsDto>>> GetSystemOverview()
        {
            try
            {
                var stats = await _dashboardService.GetSystemOverviewStatsAsync();

                var response = new ApiResponse<SystemOverviewStatsDto>(
                    data: stats,
                    message: "System overview statistics retrieved successfully.",
                    statusCode: 200,
                    isSuccess: true
                );

                return Ok(response);
            }
            catch (Exception ex)
            {
                var errorResponse = new ApiResponse<SystemOverviewStatsDto>(
                    message: "An error occurred: " + ex.Message,
                    statusCode: 500,
                    isSuccess: false
                );

                return StatusCode(500, errorResponse);
            }
        }
        [HttpGet("radiology")]
        [ProducesResponseType(typeof(ApiResponse<DepartmentDashboardDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<DepartmentDashboardDto>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse<DepartmentDashboardDto>>> GetRadiologyDashboard([FromQuery] DepartmentDashboardFilterDto filter)
        {
            try
            {
                var stats = await _dashboardService.GetRadiologyDashboardAsync(filter);

                var response = new ApiResponse<DepartmentDashboardDto>(
                    data: stats,
                    message: "Radiology dashboard statistics retrieved successfully.",
                    statusCode: 200,
                    isSuccess: true
                );

                return Ok(response);
            }
            catch (Exception ex)
            {
                var errorResponse = new ApiResponse<DepartmentDashboardDto>(
                    message: "An error occurred while retrieving radiology dashboard: " + ex.Message,
                    statusCode: 500,
                    isSuccess: false
                );

                return StatusCode(500, errorResponse);
            }
        }

        [HttpGet("lab")]
        [ProducesResponseType(typeof(ApiResponse<DepartmentDashboardDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<DepartmentDashboardDto>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse<DepartmentDashboardDto>>> GetLabDashboard([FromQuery] DepartmentDashboardFilterDto filter)
        {
            try
            {
                var stats = await _dashboardService.GetLabDashboardAsync(filter);

                var response = new ApiResponse<DepartmentDashboardDto>(
                    data: stats,
                    message: "Lab dashboard statistics retrieved successfully.",
                    statusCode: 200,
                    isSuccess: true
                );

                return Ok(response);
            }
            catch (Exception ex)
            {
                var errorResponse = new ApiResponse<DepartmentDashboardDto>(
                    message: "An error occurred while retrieving lab dashboard: " + ex.Message,
                    statusCode: 500,
                    isSuccess: false
                );

                return StatusCode(500, errorResponse);
            }
        }
        [HttpGet("pharmacy")]
        [ProducesResponseType(typeof(ApiResponse<DepartmentDashboardDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<DepartmentDashboardDto>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse<DepartmentDashboardDto>>> GetPharmacyDashboard([FromQuery] DepartmentDashboardFilterDto filter)
        {
            try
            {
                var stats = await _dashboardService.GetPharmacyDashboardAsync(filter);

                var response = new ApiResponse<DepartmentDashboardDto>(
                    data: stats,
                    message: "Pharmacy dashboard statistics retrieved successfully.",
                    statusCode: 200,
                    isSuccess: true
                );

                return Ok(response);
            }
            catch (Exception ex)
            {
                var errorResponse = new ApiResponse<DepartmentDashboardDto>(
                    message: "An error occurred while retrieving pharmacy dashboard: " + ex.Message,
                    statusCode: 500,
                    isSuccess: false
                );

                return StatusCode(500, errorResponse);
            }
        }

    }
}