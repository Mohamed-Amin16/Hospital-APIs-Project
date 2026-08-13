using Application.DTOs.Common;
using Application.DTOs.Lab;
using Application.Interfaces;
using Domain.Common;
using Domain.Enums;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LabController : ControllerBase
    {
        private readonly ILabService _labService;

        public LabController(ILabService labService)
        {
            _labService = labService;
        }

        [HttpPost("tests")]
        [ProducesResponseType(typeof(ApiResponse<LabTestDto>), StatusCodes.Status201Created)]
        public async Task<IActionResult> CreateTest([FromBody] CreateLabTestDto dto)
        {
            var response = await _labService.CreateTestAsync(dto);
            return StatusCode(response.StatusCode, response);
        }

        [HttpGet("tests")]
        [ProducesResponseType(typeof(ApiResponse<Pagination<LabTestDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetActiveLabTests(
    [FromQuery] PaginationParams param,
    [FromQuery] string? search)
        {
            try
            {
                var result = await _labService.GetAllActiveTestsAsync(param);
                return StatusCode(result.StatusCode, result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse<object>($"An error occurred: {ex.Message}", 500, false));
            }
        }

        [HttpGet("tests/{id:int}")]
        [ProducesResponseType(typeof(ApiResponse<LabTestDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<LabTestDto>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetTestById(int id)
        {
            var response = await _labService.GetTestByIdAsync(id);
            return StatusCode(response.StatusCode, response);
        }

        [HttpPut("tests/{id:int}")]
        [ProducesResponseType(typeof(ApiResponse<LabTestDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<LabTestDto>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateTest(int id, [FromBody] UpdateLabTestDto dto)
        {
            var response = await _labService.UpdateTestAsync(id, dto);
            return StatusCode(response.StatusCode, response);
        }

        [HttpDelete("tests/{id:int}")]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteTest(int id)
        {
            var response = await _labService.DeleteTestAsync(id);
            return StatusCode(response.StatusCode, response);
        }

        //[HttpPost("requests")]
        //[ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status201Created)]
        //[ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status404NotFound)]
        //public async Task<IActionResult> RequestTest([FromBody] CreateLabRequestDto dto)
        //{
        //    var response = await _labService.RequestTestAsync(dto);
        //    return StatusCode(response.StatusCode, response);
        //}

        [HttpGet("requests")]
        [ProducesResponseType(typeof(ApiResponse<Pagination<PendingLabRequestDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetLabRequests(
    [FromQuery] PaginationParams param,
    [FromQuery] LabRequestStatus? status)
        {
            try
            {
                var result = await _labService.GetRequestsAsync(param, status);
                return StatusCode(result.StatusCode, result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse<object>($"An error occurred: {ex.Message}", 500, false));
            }
        }

        [HttpGet("requests/{requestId:int}")]
        [ProducesResponseType(typeof(ApiResponse<PendingLabRequestDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<PendingLabRequestDto>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetRequestById(int requestId)
        {
            var response = await _labService.GetRequestByIdAsync(requestId);
            return StatusCode(response.StatusCode, response);
        }

        [HttpPut("requests/{requestId:int}/submit")]
        [Consumes("multipart/form-data")]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> SubmitResult(int requestId, [FromForm] SubmitLabResultDto dto)
        {
            var response = await _labService.SubmitResultAsync(requestId, dto);
            return StatusCode(response.StatusCode, response);
        }
        [HttpGet("patient/{patientId}")]
        [ProducesResponseType(typeof(ApiResponse<List<PatientLabRequestsDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<List<PatientLabRequestsDto>>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetAllLabRequestsByPatientId(int patientId)
        {
            try
            {
                var result = await _labService.GetAllLabRequestsByPatientIdAsync(patientId);
                return StatusCode(result.StatusCode, result);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new ApiResponse<List<PatientLabRequestsDto>>(
                    message: $"An error occurred while retrieving lab requests: {ex.Message}",
                    statusCode: 500
                ));
            }
        }

        [HttpGet("patient/{patientId}/latest")]
        [ProducesResponseType(typeof(ApiResponse<PatientLabRequestsDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<PatientLabRequestsDto>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetLatestLabResultByPatientId(int patientId)
        {
            try
            {
                var result = await _labService.GetLatestLabResultByPatientIdAsync(patientId);
                return StatusCode(result.StatusCode, result);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new ApiResponse<PatientLabRequestsDto>(
                    message: $"An error occurred while retrieving the latest lab result: {ex.Message}",
                    statusCode: 500
                ));
            }
        }
    }
}

