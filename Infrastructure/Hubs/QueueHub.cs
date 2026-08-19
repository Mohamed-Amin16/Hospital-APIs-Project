using Microsoft.AspNetCore.SignalR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Hubs
{
    public class QueueHub : Hub
    {
        public async Task JoinUserGroup(string userId)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, $"user_{userId}");
        }
        public async Task JoinScheduleGroup(string doctorScheduleId)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, $"schedule_{doctorScheduleId}");
        }
        public async Task LeaveScheduleGroup(string doctorScheduleId)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"schedule_{doctorScheduleId}");
        }
    }
}