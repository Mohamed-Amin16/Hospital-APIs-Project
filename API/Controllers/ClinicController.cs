using Application.DTOs;
using Application.DTOs.Clinic;
using Application.Interfaces;
using Domain.Common;
using Infrastructure.Services;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClinicsController : ControllerBase
    {
        private readonly IClinicServices _clinicServices;

        public ClinicsController(IClinicServices clinicServices)
        {
            _clinicServices = clinicServices;
        }
        [HttpGet("GetClinicName")]
        public async Task<IActionResult> GetClinicName(string ? name)
        {
                
            var result = await _clinicServices.GetClinicNameAsync(name); 
            return Ok(result);
        }

        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<List<ClinicDto>>), StatusCodes.Status200OK)]

        public async Task<IActionResult> GetAll([FromQuery] string? name = null)
        {
            try
            {
                var clinics = await _clinicServices.GetAllAsync(name);

                if (clinics == null || !clinics.Any())
                {
                    return Ok(new ApiResponse<List<ClinicDto>>(
                        data: null,
                        message: "No clinics found.",
                        statusCode: 404,
                        isSuccess: false
                    ));
                }

                return Ok(new ApiResponse<List<ClinicDto>>(
                    data: clinics,
                    message: "Clinics retrieved successfully.",
                    statusCode: 200,
                    isSuccess: true
                ));
            }
            catch (Exception ex)
            {
                return Ok(new ApiResponse<List<ClinicDto>>(
                    data: null,
                    message: $"An error occurred while retrieving clinics: {ex.Message}",
                    statusCode: 500,
                    isSuccess: false
                ));
            }
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiResponse<ClinicDto>), StatusCodes.Status200OK)]

        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var clinicDto = await _clinicServices.GetByIdAsync(id);

                if (clinicDto == null)
                {
                    return Ok(new ApiResponse<ClinicDto>(
                        data: null,
                        message: $"Clinic with ID {id} not found.",
                        statusCode: 404,
                        isSuccess: false
                    ));
                }

                return Ok(new ApiResponse<ClinicDto>(
                    data: clinicDto,
                    message: "Clinic retrieved successfully.",
                    statusCode: 200,
                    isSuccess: true
                ));
            }
            catch (Exception ex)
            {
                return Ok(new ApiResponse<ClinicDto>(
                    data: null,
                    message: $"An error occurred while retrieving the clinic: {ex.Message}",
                    statusCode: 500,
                    isSuccess: false
                ));
            }
        }

        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<ClinicDto>), StatusCodes.Status200OK)]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> Create([FromForm] CreateClinicDto dto)
        {
            try
            {
                var createdClinic = await _clinicServices.AddAsync(dto);

                if (createdClinic == null)
                {
                    return Ok(new ApiResponse<ClinicDto>(
                        data: null,
                        message: "Failed to create clinic.",
                        statusCode: 400,
                        isSuccess: false
                    ));
                }

                return StatusCode(201, new ApiResponse<ClinicDto>(
                    data: createdClinic,
                    message: "Clinic created successfully.",
                    statusCode: 201,
                    isSuccess: true
                ));
            }
            catch (Exception ex)
            {
                return Ok(new ApiResponse<ClinicDto>(
                    data: null,
                    message: $"An error occurred while creating the clinic: {ex.Message}",
                    statusCode: 500,
                    isSuccess: false
                ));
            }
        }

        [HttpPut("{id}")]

        [ProducesResponseType(typeof(ApiResponse<ClinicDto>), StatusCodes.Status200OK)]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> Update(int id, [FromForm] UpdateClinicDto dto)
        {
            try
            {
                var updatedClinic = await _clinicServices.UpdateAsync(id, dto);

                if (updatedClinic == null)
                {
                    return Ok(new ApiResponse<ClinicDto>(
                        data: null,
                        message: $"Clinic with ID {id} not found to update.",
                        statusCode: 404,
                        isSuccess: false
                    ));
                }

                return Ok(new ApiResponse<ClinicDto>(
                    data: updatedClinic,
                    message: "Clinic updated successfully.",
                    statusCode: 200,
                    isSuccess: true
                ));
            }
            catch (Exception ex)
            {
                return Ok(new ApiResponse<ClinicDto>(
                    data: null,
                    message: $"An error occurred while updating the clinic: {ex.Message}",
                    statusCode: 500,
                    isSuccess: false
                ));
            }
        }

        [HttpDelete("{id}")]

        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]

        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var isDeleted = await _clinicServices.DeleteAsync(id);

                if (!isDeleted)
                {
                    return Ok(new ApiResponse<object>(
                        data: null,
                        message: $"Clinic with ID {id} not found.",
                        statusCode: 404,
                        isSuccess: false
                    ));
                }

                return Ok(new ApiResponse<object>(
                    data: null,
                    message: "Clinic deleted successfully.",
                    statusCode: 200,
                    isSuccess: true
                ));
            }
            catch (Exception ex)
            {
                return Ok(new ApiResponse<object>(
                    data: null,
                    message: $"An error occurred while deleting the clinic: {ex.Message}",
                    statusCode: 500,
                    isSuccess: false
                ));
            }
        }
    }
}