using Application.DTOs.Common;
using Application.DTOs.LabTechnician;
using Application.DTOs.Pharmacist;
using Application.DTOs.Radiology;
using Application.DTOs.Visit;
using Application.Interfaces.Services;
using Domain.Common;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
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
        [ProducesResponseType(typeof(ApiResponse<int>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<int>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<int>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> CreateVisit(int Id)
        {
            try
            {
                var result = await _visitService.CreateVisitAsync(Id);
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
        [HttpGet("by-appointment/{appointmentId}")]
        [ProducesResponseType(typeof(ApiResponse<int>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetVisitIdByAppointmentId(int appointmentId)
        {
            try
            {
                var result = await _visitService.GetVisitIdByAppointmentIdAsync(appointmentId);
                return StatusCode(result.StatusCode, result);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new ApiResponse<int>(default, $"An error occurred: {ex.Message}", 500, false));
            }
        }

        [HttpPatch("{visitId}/diagnosis")]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        public async Task<IActionResult> UpdateVisitDiagnosis(int visitId, [FromBody] UpdateDiagnosisDto dto)
        {
            try
            {
                var result = await _visitService.UpdateVisitDiagnosisAsync(visitId, dto.Diagnosis);
                return StatusCode(result.StatusCode, result);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new ApiResponse<bool>(false, $"An error occurred: {ex.Message}", 500, false));
            }
        }
        [Consumes("multipart/form-data")]
        [HttpPatch("{visitId}/prescription-image")]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        public async Task<IActionResult> UpdateVisitPrescriptionImage(int visitId, [FromForm] UpdatePrescriptionImageDto dto)
        {
            try
            {
                var result = await _visitService.UpdateVisitPrescriptionImageAsync(visitId, dto.PrescriptionImageFile);
                return StatusCode(result.StatusCode, result);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new ApiResponse<bool>(false, $"An error occurred: {ex.Message}", 500, false));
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


        // --- Radiology Endpoints ---
        [HttpPost("{visitId}/radiology")]
        [ProducesResponseType(typeof(ApiResponse<int>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<int>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> AddRadiologyRequest(int visitId, [FromBody] Application.DTOs.Radiology.CreateRadiologyRequestDto dto)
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




        [HttpGet("prescriptions-visits")]
        [ProducesResponseType(typeof(ApiResponse<Pagination<PharmacistVisitResponseDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetVisitsForPharmacist([FromQuery] PaginationParams param,[FromQuery] bool? isDispensed)
        {
            try
            {
                var result = await _visitService.GetVisitsForPharmacistAsync(param, isDispensed);
                return StatusCode(result.StatusCode, result);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new ApiResponse<Pagination<PharmacistVisitResponseDto>>(
                    message: $"An error occurred: {ex.Message}",
                    statusCode: 500
                ));
            }
        }

        //[HttpGet("radiology-visits")]
        //[ProducesResponseType(typeof(ApiResponse<Pagination<RadiologistVisitResponseDto>>), StatusCodes.Status200OK)]
        //public async Task<IActionResult> GetVisitsForRadiologist([FromQuery] PaginationParams param)
        //{
        //    try
        //    {
        //        var result = await _visitService.GetVisitsForRadiologistAsync(param);
        //        return StatusCode(result.StatusCode, result);
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(StatusCodes.Status500InternalServerError, new ApiResponse<Pagination<RadiologistVisitResponseDto>>(
        //            message: $"An error occurred: {ex.Message}",
        //            statusCode: 500
        //        ));
        //    }


        //}


        //[HttpGet("lab-visits")]
        //[ProducesResponseType(typeof(ApiResponse<Pagination<LabTechVisitResponseDto>>), StatusCodes.Status200OK)]
        //public async Task<IActionResult> GetVisitsForLabTechnician([FromQuery] PaginationParams param)
        //{
        //    try
        //    {
        //        var result = await _visitService.GetVisitsForLabTechnicianAsync(param);
        //        return StatusCode(result.StatusCode, result);
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(StatusCodes.Status500InternalServerError, new ApiResponse<Pagination<LabTechVisitResponseDto>>(
        //            message: $"An error occurred: {ex.Message}",
        //            statusCode: 500
        //        ));
        //    }
        //}

        //[HttpGet("comprehensive-search")]
        //[ProducesResponseType(typeof(ApiResponse<Pagination<ComprehensiveVisitResponseDto>>), StatusCodes.Status200OK)]
        //public async Task<IActionResult> GetComprehensiveVisits([FromQuery] ComprehensiveFilterParams param)
        //{
        //    try
        //    {
        //        var result = await _visitService.GetComprehensiveVisitsAsync(param);
        //        return StatusCode(result.StatusCode, result);
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(StatusCodes.Status500InternalServerError, new ApiResponse<Pagination<ComprehensiveVisitResponseDto>>(
        //            message: $"An error occurred: {ex.Message}",
        //            statusCode: 500
        //        ));
        //    }
        //}
    }
}