using Application.DTOs.Common;
using Application.DTOs.Radiology;
using Application.Interfaces;
using Domain.Common;
using Domain.Enums;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class RadiologyController : ControllerBase
    {
        private readonly IRadiologyService _radiologyService;

        public RadiologyController(IRadiologyService radiologyService)
        {
            _radiologyService = radiologyService;
        }

        [HttpPost("tests")]
        [ProducesResponseType(typeof(ApiResponse<RadiologyTestDto>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<RadiologyTestDto>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateTest([FromBody] CreateRadiologyTestDto dto)
        {
            var response = await _radiologyService.CreateTestAsync(dto);
            return StatusCode(response.StatusCode, response);
        }

        [HttpGet("tests")]
        [ProducesResponseType(typeof(ApiResponse<Pagination<RadiologyTestDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetActiveTests([FromQuery] PaginationParams param)
        {
            try
            {
                var result = await _radiologyService.GetAllActiveTestsAsync(param);
                return StatusCode(result.StatusCode, result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse<object>($"An error occurred: {ex.Message}", 500, false));
            }
        }

        [HttpGet("tests/{id:int}")]
        [ProducesResponseType(typeof(ApiResponse<RadiologyTestDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<RadiologyTestDto>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetTestById(int id)
        {
            var response = await _radiologyService.GetTestByIdAsync(id);
            return StatusCode(response.StatusCode, response);
        }

        [HttpGet("requests")]
        [ProducesResponseType(typeof(ApiResponse<Pagination<PendingRadiologyRequestDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetRadiologyRequests(
    [FromQuery] PaginationParams param,
    [FromQuery] RadiologyRequestStatus? status
    )
        {
            try
            {
                var result = await _radiologyService.GetRequestsAsync(param, status);
                return StatusCode(result.StatusCode, result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse<object>($"An error occurred: {ex.Message}", 500, false));
            }
        }
        [HttpGet("requests/{requestId:int}")]
        [ProducesResponseType(typeof(ApiResponse<PendingRadiologyRequestDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<PendingRadiologyRequestDto>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetRequestById(int requestId)
        {
            var response = await _radiologyService.GetRequestByIdAsync(requestId);
            return StatusCode(response.StatusCode, response);
        }

        [HttpPut("requests/{requestId:int}/result")]
        [Consumes("multipart/form-data")]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> SubmitResult(int requestId, [FromForm] SubmitRadiologyResultDto dto)
        {
            var response = await _radiologyService.SubmitResultAsync(requestId, dto);
            return StatusCode(response.StatusCode, response);
        }
        [HttpPut("tests/{id:int}")]
        [ProducesResponseType(typeof(ApiResponse<RadiologyTestDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<RadiologyTestDto>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateTest(int id, [FromBody] UpdateRadiologyTestDto dto)
        {
            var response = await _radiologyService.UpdateTestAsync(id, dto);
            return StatusCode(response.StatusCode, response);
        }

        [HttpDelete("tests/{id:int}")]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteTest(int id)
        {
            var response = await _radiologyService.DeleteTestAsync(id);
            return StatusCode(response.StatusCode, response);
        }
        [HttpGet("patient/{patientId}")]
        [ProducesResponseType(typeof(ApiResponse<List<PatientRadiologyRequestsDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<List<PatientRadiologyRequestsDto>>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetAllRadiologyRequestsByPatientId(int patientId)
        {
            try
            {
                var result = await _radiologyService.GetAllRadiologyRequestsByPatientIdAsync(patientId);
                return StatusCode(result.StatusCode, result);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new ApiResponse<List<PatientRadiologyRequestsDto>>(
                    message: $"An error occurred while retrieving radiology requests: {ex.Message}",
                    statusCode: 500
                ));
            }
        }

        [HttpGet("patient/{patientId}/latest")]
        [ProducesResponseType(typeof(ApiResponse<PatientRadiologyRequestsDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<PatientRadiologyRequestsDto>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetLatestRadiologyResultByPatientId(int patientId)
        {
            try
            {
                var result = await _radiologyService.GetLatestRadiologyResultByPatientIdAsync(patientId);
                return StatusCode(result.StatusCode, result);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new ApiResponse<PatientRadiologyRequestsDto>(
                    message: $"An error occurred while retrieving the latest radiology result: {ex.Message}",
                    statusCode: 500
                ));
            }
        }
    }
}