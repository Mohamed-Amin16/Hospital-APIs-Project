using Application.DTOs.Common;
using Application.DTOs.Queue;
using Application.Interfaces;
using Domain.Common;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class QueueController : ControllerBase
    {
        private readonly IQueueService _queueService;

        public QueueController(IQueueService queueService)
        {
            _queueService = queueService;
        }

        [HttpGet("schedule/{doctorScheduleId}")]
        [ProducesResponseType(typeof(ApiResponse<Pagination<QueueDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<Pagination<QueueDto>>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<Pagination<QueueDto>>>> GetQueueByScheduleId(
            int doctorScheduleId,
            [FromQuery] PaginationParams param)
        {
            var response = await _queueService.GetQueueByScheduleIdAsync(doctorScheduleId, param);
            return StatusCode(response.StatusCode, response);
        }

        [HttpGet("schedule/{doctorScheduleId}/current")]
        [ProducesResponseType(typeof(ApiResponse<QueueDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<QueueDto>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<QueueDto>>> GetCurrentPatientInQueue(int doctorScheduleId)
        {
            var response = await _queueService.GetCurrentPatientInQueueAsync(doctorScheduleId);
            return StatusCode(response.StatusCode, response);
        }

        [HttpPost("appointment/{appointmentId}/start")]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse<bool>>> StartPatientSession(int appointmentId)
        {
            var response = await _queueService.StartPatientSessionAsync(appointmentId);
            return StatusCode(response.StatusCode, response);
        }
        [HttpPost("appointment/{appointmentId}/complete")]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<bool>>> CompletePatientSession(int appointmentId)
        {
            var response = await _queueService.CompletePatientSessionAsync(appointmentId);
            return StatusCode(response.StatusCode, response);
        }

        [HttpPost("appointment/{appointmentId}/delay")]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse<bool>>> DelayPatientInQueue(int appointmentId)
        {
            var response = await _queueService.DelayPatientInQueueAsync(appointmentId);
            return StatusCode(response.StatusCode, response);
        }

        [HttpGet("appointment/{appointmentId}/tracking")]
        [ProducesResponseType(typeof(ApiResponse<PatientQueueTrackingDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<PatientQueueTrackingDto>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<PatientQueueTrackingDto>>> GetPatientQueueTracking(int appointmentId)
        {
            var response = await _queueService.GetPatientQueueTrackingAsync(appointmentId);
            return StatusCode(response.StatusCode, response);
        }
    }
}