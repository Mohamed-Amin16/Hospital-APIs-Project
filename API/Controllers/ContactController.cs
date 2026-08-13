using Application.DTOs.Contact;
using Application.Interfaces;
using Domain.Common;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ContactController : ControllerBase
    {
        private readonly IEmailSservicee _emailService;

        public ContactController(IEmailSservicee emailService)
        {
            _emailService = emailService;
        }

        [HttpPost("send-to-hospital")]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        public async Task<IActionResult> SendMessageToHospital([FromBody] SendHospitalMessageDto dto)
        {
            try
            {
                var result = await _emailService.SendMessageToHospitalAsync(dto);
                return StatusCode(result.StatusCode, result);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new ApiResponse<bool>(
                    message: $"An error occurred: {ex.Message}",
                    statusCode: 500
                ));
            }
        }
    }
}
