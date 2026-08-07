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
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<RadiologyTestDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllActiveTests([FromQuery] string? search)
        {
            var response = await _radiologyService.GetAllActiveTestsAsync(search);
            return StatusCode(response.StatusCode, response);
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
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<PendingRadiologyRequestDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetRequests([FromQuery] RadiologyRequestStatus? status, [FromQuery] string? search)
        {
            var response = await _radiologyService.GetRequestsAsync(status, search);
            return StatusCode(response.StatusCode, response);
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
    }
}