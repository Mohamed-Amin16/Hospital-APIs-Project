using Application.DTOs.DoctorSchedule;
using Application.Interfaces;
using Domain.Common;
using Domain.Enums;
using Infrastructure.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DoctorSchedulesController : ControllerBase
    {
        private readonly IDoctorScheduleService _scheduleService;

        public DoctorSchedulesController(IDoctorScheduleService scheduleService)
        {
            _scheduleService = scheduleService;
        }


        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<DoctorScheduleDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> Create([FromBody] CreateDoctorScheduleDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _scheduleService.CreateAsync(dto);

            if (!result.IsSuccess)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<List<DoctorScheduleDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll([FromQuery] DoctorScheduleFilterDto filter)
        {
            var result = await _scheduleService.GetAllAsync(filter);
            return Ok(result);
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiResponse<DoctorScheduleDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _scheduleService.GetByIdAsync(id);

            if (!result.IsSuccess)
                return NotFound(result);

            return Ok(result);
        }
        [HttpGet("{doctorId}/month/{month}")]
        [ProducesResponseType(typeof(ApiResponse<List<DoctorAvailableSlotsDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetSchedualByMonth([FromRoute] int doctorId, [FromRoute] int month)
        {
            var result = await _scheduleService.GetAvailableSlotsByMonthAsync(month, doctorId);
            return Ok(result);
        }
        [ProducesResponseType(typeof(ApiResponse<List<DoctorDaySlotsDto>>), StatusCodes.Status200OK)]
        [HttpGet("{doctorId}/date/{date}")]
        public async Task<IActionResult> GetSlotsByDay([FromRoute] int doctorId, [FromRoute] DateOnly date)
        {
            var result = await _scheduleService.GetAvailableSlotsByDayAsync(doctorId, date);
            return Ok(result);
        }
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(ApiResponse<DoctorScheduleDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateDoctorScheduleDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _scheduleService.UpdateAsync(id, dto);

            if (!result.IsSuccess)
                return NotFound(result);

            return Ok(result);
        }
        [HttpPatch("{id}/status")]
        [ProducesResponseType(typeof(ApiResponse<DoctorScheduleDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> UpdateStatus(int id,  ScheduleStatus newStatus)
        {
            var result = await _scheduleService.UpdateStatusAsync(id, newStatus);

            if (!result.IsSuccess)
            {
                return StatusCode(result.StatusCode, result);
            }

            return Ok(result);
        }
        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _scheduleService.DeleteAsync(id);

            if (!result.IsSuccess)
                return NotFound(result);

            return Ok(result);
        }
    }
}