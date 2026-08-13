using Application.DTOs.Appointment;
using Application.Interfaces;
using Domain.Common;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AppointmentsController : ControllerBase
    {
        private readonly IAppointmentService _appointmentService;

        public AppointmentsController(IAppointmentService appointmentService)
        {
            _appointmentService = appointmentService;
        }

        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<AppointmentDto>), StatusCodes.Status201Created)]
        public async Task<IActionResult> Create([FromBody] CreateAppointmentDto dto)
        {
            try
            {
                var result = await _appointmentService.CreateAppointmentAsync(dto);

                return StatusCode(result.StatusCode, result);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new ApiResponse<AppointmentDto>(
                    data: null,
                    message: $"An error occurred while creating the appointment: {ex.Message}",
                    statusCode: 500,
                    isSuccess: false
                ));
            }
        }
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiResponse<AppointmentDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<AppointmentDto>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var result = await _appointmentService.GetByIdAsync(id);
                return StatusCode(result.StatusCode, result);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new ApiResponse<AppointmentDto>(
                    message: $"An error occurred while retrieving the appointment: {ex.Message}",
                    statusCode: 500
                ));
            }
        }

        [HttpGet]                 //ApiResponse<Pagination<AppointmentDto>>                      
        [ProducesResponseType(typeof(ApiResponse<Pagination<AppointmentDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll([FromQuery] AppointmentSpecParams specParams)
        {
            try
            {
                var result = await _appointmentService.GetAllAsync(specParams);
                return StatusCode(result.StatusCode, result);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new ApiResponse<IEnumerable<AppointmentDto>>(
                    message: $"An error occurred while retrieving appointments: {ex.Message}",
                    statusCode: 500
                ));
            }
        }
        [HttpPost("book-by-employee")]
        [ProducesResponseType(typeof(ApiResponse<AppointmentDto>), StatusCodes.Status201Created)]
        public async Task<IActionResult> CreateByEmployee([FromBody] CreateAppointmentByEmployeeDto dto)
        {
            try
            {
                var result = await _appointmentService.CreateAppointmentByEmployeeAsync(dto);
                return StatusCode(result.StatusCode, result);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new ApiResponse<AppointmentDto>(
                    message: $"An error occurred while booking appointment: {ex.Message}",
                    statusCode: 500
                ));
            }
        }
        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        public async Task<IActionResult> DeleteAppointment(int id)
        {
            var result = await _appointmentService.DeleteAppointmentAsync(id);
            return StatusCode(result.StatusCode, result);
        }
        [HttpGet("patient/{patientId}/latest")]
        [ProducesResponseType(typeof(ApiResponse<LatestAppointmentDetailsDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<LatestAppointmentDetailsDto>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetLatestByPatientId(int patientId)
        {
            try
            {
                var result = await _appointmentService.GetLatestAppointmentByPatientIdAsync(patientId);
                return StatusCode(result.StatusCode, result);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new ApiResponse<LatestAppointmentDetailsDto>(
                    message: $"An error occurred while retrieving the latest appointment: {ex.Message}",
                    statusCode: 500
                ));
            }
        }
    }
}
