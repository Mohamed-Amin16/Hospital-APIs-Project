using Application.DTOs.Notifications;
using Application.Interfaces;
using Domain.Common;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class NotificationController : ControllerBase
    {
        private readonly INotificationService _notificationService;

        public NotificationController(INotificationService notificationService)
        {
            _notificationService = notificationService;
        }

        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<List<NotificationDto>>),StatusCodes.Status200OK)]
        public async Task<IActionResult> GetNotifications([FromQuery] string? userId = null)
        {
            try
            {
                var result = await _notificationService.GetAsync(userId);

                return StatusCode(result.StatusCode, result);
            }
            catch (Exception ex)
            {
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    new ApiResponse<List<NotificationDto>>(
                        message: $"An error occurred: {ex.Message}",
                        statusCode: 500
                    )
                );
            }
        }
        [HttpGet("unread-count")]
        [ProducesResponseType(typeof(ApiResponse<int>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetUnreadCount([FromQuery] string userId)
        {
            try
            {
                var result = await _notificationService.GetUnreadCountAsync(userId);
                return StatusCode(result.StatusCode, result);
            }
            catch (Exception ex)
            {
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    new ApiResponse<int>(
                        message: $"An error occurred: {ex.Message}",
                        statusCode: 500
                    )
                );
            }
        }

        [HttpPatch("mark-all-as-read")]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        public async Task<IActionResult> MarkAllAsRead([FromQuery] string userId)
        {
            try
            {
                var result = await _notificationService.MarkAllAsReadAsync(userId);
                return StatusCode(result.StatusCode, result);
            }
            catch (Exception ex)
            {
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    new ApiResponse<bool>(
                        message: $"An error occurred: {ex.Message}",
                        statusCode: 500
                    )
                );
            }
        }
    }
}