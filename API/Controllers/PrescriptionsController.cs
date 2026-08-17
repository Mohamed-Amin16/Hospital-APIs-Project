using Application.DTOs.Common;
using Application.DTOs.Prescription;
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
    public class PrescriptionsController : ControllerBase
    {
        private readonly IPrescriptionService _prescriptionService;

        public PrescriptionsController(IPrescriptionService prescriptionService)
        {
            _prescriptionService = prescriptionService;
        }
        [HttpGet("patient/{patientId}")]
        [ProducesResponseType(typeof(ApiResponse<List<PatientPrescriptionDetailsDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<List<PatientPrescriptionDetailsDto>>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetAllPrescriptionsByPatientId(int patientId)
        {
            try
            {
                var result = await _prescriptionService.GetAllPrescriptionsByPatientIdAsync(patientId);
                return StatusCode(result.StatusCode, result);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new ApiResponse<List<PatientPrescriptionDetailsDto>>(
                    message: $"An error occurred while retrieving prescriptions: {ex.Message}",
                    statusCode: 500
                ));
            }
        }

        [HttpGet("patient/{patientId}/latest")]
        [ProducesResponseType(typeof(ApiResponse<PatientPrescriptionDetailsDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<PatientPrescriptionDetailsDto>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetLatestPrescriptionByPatientId(int patientId)
        {
            try
            {
                var result = await _prescriptionService.GetLatestPrescriptionByPatientIdAsync(patientId);
                return StatusCode(result.StatusCode, result);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new ApiResponse<PatientPrescriptionDetailsDto>(
                    message: $"An error occurred while retrieving the latest prescription: {ex.Message}",
                    statusCode: 500
                ));
            }
        }

        [HttpGet("{id}/dispense-details")]
        public async Task<IActionResult> GetDispenseDetails(int id)
        {
            var result = await _prescriptionService.GetDispenseDetailsAsync(id);
            return StatusCode(result.StatusCode, result);
        }
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<Pagination<PrescriptionResponseDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll([FromQuery] PaginationParams param)
        {
            try
            {
                var result = await _prescriptionService.GetAllAsync(param);
                return StatusCode(result.StatusCode, result);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new ApiResponse<Pagination<PrescriptionResponseDto>>(
                    message: $"An error occurred while retrieving prescriptions: {ex.Message}",
                    statusCode: 500
                ));
            }
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiResponse<PrescriptionResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<PrescriptionResponseDto>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var result = await _prescriptionService.GetByIdAsync(id);
                return StatusCode(result.StatusCode, result);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new ApiResponse<PrescriptionResponseDto>(
                    message: $"An error occurred while retrieving the prescription: {ex.Message}",
                    statusCode: 500
                ));
            }
        }

    }
}