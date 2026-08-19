using Application.DTOs.Notifications;
using Application.Interfaces;
using Domain.Common;
using Domain.Entities;
using Infrastructure.Data;
using Infrastructure.Hubs;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services
{
    public class NotificationService : INotificationService
    {
        private readonly ApplicationDbContext _context;

        private readonly IHubContext<QueueHub> _hubContext;
        public NotificationService(ApplicationDbContext context, IHubContext<QueueHub> hubContext)
        {
            _context = context;

            _hubContext = hubContext;
        }
        public async Task<ApiResponse<List<NotificationDto>>> GetAsync(string? userId = null)
        {
            var query = _context.Notifications
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrEmpty(userId))
            {
                query = query.Where(n => n.UserId == userId);
            }

            var notifications = await query
                .OrderByDescending(n => n.CreatedAt)
                .Select(n => new NotificationDto
                {
                    Id = n.Id,
                    Message = n.Message,
                    CreatedAt = n.CreatedAt,
                    IsRead = n.IsRead
                })
                .ToListAsync();

            return new ApiResponse<List<NotificationDto>>(
                notifications,
                "Notifications retrieved successfully.",
                200
            );
        }

        public async Task AddAsync(string userId, string message)
        {
            var notification = new Notification
            {
                UserId = userId,
                Message = message,
                CreatedAt = DateTime.UtcNow,
                IsRead = false
            };

            _context.Notifications.Add(notification);

            await _context.SaveChangesAsync();
        }
        public async Task<ApiResponse<int>> GetUnreadCountAsync(string userId)
        {
            var count = await _context.Notifications
                .AsNoTracking()
                .Where(n => n.UserId == userId && !n.IsRead)
                .CountAsync();

            return new ApiResponse<int>(count, "Unread notifications count retrieved successfully.", 200);
        }

        public async Task<ApiResponse<bool>> MarkAllAsReadAsync(string userId)
        {
            var unreadNotifications = await _context.Notifications
                .Where(n => n.UserId == userId && !n.IsRead)
                .ToListAsync();

            if (!unreadNotifications.Any())
            {
                return new ApiResponse<bool>(true, "No unread notifications found.", 200);
            }

            foreach (var notification in unreadNotifications)
            {
                notification.IsRead = true;
            }

            _context.Notifications.UpdateRange(unreadNotifications);
            await _context.SaveChangesAsync();
            await _hubContext.Clients.Group($"user_{userId}")
        .SendAsync("NotificationsMarkedAsRead");

            return new ApiResponse<bool>(true, "All notifications marked as read successfully.", 200);
        }
    }
}
