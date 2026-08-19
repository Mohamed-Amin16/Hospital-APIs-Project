using Application.DTOs.Notifications;
using Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface INotificationService
    {
        Task<ApiResponse<List<NotificationDto>>> GetAsync(string? userId = null);
        Task AddAsync(string userId, string message);
        Task<ApiResponse<int>> GetUnreadCountAsync(string userId);
        Task<ApiResponse<bool>> MarkAllAsReadAsync(string userId);
    }
}
