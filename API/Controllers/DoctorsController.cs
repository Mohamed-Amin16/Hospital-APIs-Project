using Application.DTOs.Doctor;
using Application.Interfaces;
using Domain.Common;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DoctorsController : ControllerBase
    {
        private readonly IDoctorService _doctorService;

        public DoctorsController(IDoctorService doctorService)
        {
            _doctorService = doctorService;
        }

        // 1️⃣ جلب كل الدكاترة
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<List<DoctorDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll([FromQuery] DoctorFilterDto filter)
        {
            var result = await _doctorService.GetAllAsync(filter);
            return Ok(result);
        }

        // 2️⃣ جلب دكتور محدد بالـ ID
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiResponse<DoctorDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _doctorService.GetByIdAsync(id);

            if (!result.IsSuccess)
                return NotFound(result);

            return Ok(result);
        }

        [HttpPut("{id}")]
        [Consumes("multipart/form-data")]

        [ProducesResponseType(typeof(ApiResponse<DoctorDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> Update(int id, [FromForm] UpdateDoctorDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _doctorService.UpdateAsync(id, dto);

            if (!result.IsSuccess)
                return NotFound(result);

            return Ok(result);
        }
        
        [HttpGet("for-patients")]
        public async Task<IActionResult> GetDoctorsForPatients([FromQuery] DoctorFilterDto filter)
        {
            var result = await _doctorService.GetDoctorCardsForPatientsAsync(filter);
            return Ok(result);
        }


        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _doctorService.DeleteAsync(id);

            if (!result.IsSuccess)
                return NotFound(result);

            return Ok(result);
        }
    }
}