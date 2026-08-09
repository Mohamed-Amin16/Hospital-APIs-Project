using Application.DTOs.Visit;
using Application.Interfaces.Services;
using Domain.Common;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VisitsController : ControllerBase
    {
        private readonly IVisitService _visitService;

        public VisitsController(IVisitService visitService)
        {
            _visitService = visitService;
        }

        [HttpPost]
        [Consumes("multipart/form-data")]
        [ProducesResponseType(typeof(ApiResponse<int>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<int>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<int>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> CreateVisit([FromForm] CreateVisitDto dto)
        {
            try
            {
                var result = await _visitService.CreateVisitAsync(dto);
                return StatusCode(result.StatusCode, result);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new ApiResponse<int>(
                    message: $"An error occurred while creating the visit: {ex.Message}",
                    statusCode: 500
                ));
            }
        }

        [HttpGet("{visitId}")]
        [ProducesResponseType(typeof(ApiResponse<VisitDetailsDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<VisitDetailsDto>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetVisitDetails(int visitId)
        {
            try
            {
                var result = await _visitService.GetVisitDetailsAsync(visitId);
                return StatusCode(result.StatusCode, result);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new ApiResponse<VisitDetailsDto>(
                    message: $"An error occurred while retrieving visit details: {ex.Message}",
                    statusCode: 500
                ));
            }
        }
        [HttpPut("{visitId}")]
        [Consumes("multipart/form-data")]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateVisit(int visitId, [FromForm] UpdateVisitDto dto)
        {
            try
            {
                var result = await _visitService.UpdateVisitAsync(visitId, dto);
                return StatusCode(result.StatusCode, result);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new ApiResponse<bool>(
                    message: $"An error occurred while updating the visit diagnosis: {ex.Message}",
                    statusCode: 500
                ));
            }
        }

        // --- Radiology Endpoints ---
        [HttpPost("{visitId}/radiology")]
        [ProducesResponseType(typeof(ApiResponse<int>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<int>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> AddRadiologyRequest(int visitId, [FromBody] CreateRadiologyRequestDto dto)
        {
            try
            {
                var result = await _visitService.AddRadiologyRequestAsync(visitId, dto);
                return StatusCode(result.StatusCode, result);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new ApiResponse<int>(
                    message: $"An error occurred while adding the radiology request: {ex.Message}",
                    statusCode: 500
                ));
            }
        }

        [HttpDelete("radiology/{requestId}")]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteRadiologyRequest(int requestId)
        {
            try
            {
                var result = await _visitService.DeleteRadiologyRequestAsync(requestId);
                return StatusCode(result.StatusCode, result);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new ApiResponse<bool>(
                    message: $"An error occurred while deleting the radiology request: {ex.Message}",
                    statusCode: 500
                ));
            }
        }

        // --- Lab Endpoints ---
        [HttpPost("{visitId}/labs")]
        [ProducesResponseType(typeof(ApiResponse<int>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<int>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> AddLabRequest(int visitId, [FromBody] CreateLabRequestDto dto)
        {
            try
            {
                var result = await _visitService.AddLabRequestAsync(visitId, dto);
                return StatusCode(result.StatusCode, result);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new ApiResponse<int>(
                    message: $"An error occurred while adding the lab request: {ex.Message}",
                    statusCode: 500
                ));
            }
        }

        [HttpDelete("labs/{requestId}")]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteLabRequest(int requestId)
        {
            try
            {
                var result = await _visitService.DeleteLabRequestAsync(requestId);
                return StatusCode(result.StatusCode, result);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new ApiResponse<bool>(
                    message: $"An error occurred while deleting the lab request: {ex.Message}",
                    statusCode: 500
                ));
            }
        }

        // --- Prescription Endpoints ---
        [HttpPost("{visitId}/prescription")]
        [ProducesResponseType(typeof(ApiResponse<int>), StatusCodes.Status201Created)]
        public async Task<IActionResult> CreatePrescription(int visitId, CreateVisitPrescriptionDto dto)
        {
            try
            {
                var result = await _visitService.CreatePrescriptionForVisitAsync(visitId, dto);
                return StatusCode(result.StatusCode, result);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new ApiResponse<int>(
                    message: $"An error occurred while creating the prescription: {ex.Message}",
                    statusCode: 500
                ));
            }
        }

        [HttpDelete("prescription/{prescriptionId}")]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeletePrescription(int prescriptionId)
        {
            try
            {
                var result = await _visitService.DeletePrescriptionAsync(prescriptionId);
                return StatusCode(result.StatusCode, result);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new ApiResponse<bool>(
                    message: $"An error occurred while deleting the prescription: {ex.Message}",
                    statusCode: 500
                ));
            }
        }
    }
}