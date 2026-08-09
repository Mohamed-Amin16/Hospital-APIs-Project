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