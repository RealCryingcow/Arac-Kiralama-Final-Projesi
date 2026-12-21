using System.Collections.Concurrent;
using System.Security.Claims;
using AracKiralamaAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace AracKiralamaAPI.Hubs
{
    [Authorize(Roles = RoleNames.Panel)]
    public class AdminHub : Hub
    {
        public const string Group = "panel";
        private static readonly ConcurrentDictionary<string, string> Online = new();

        public override async Task OnConnectedAsync()
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, Group);
            Online[Context.ConnectionId] = Context.User?.FindFirst("fullName")?.Value ?? Context.User?.FindFirst(ClaimTypes.Email)?.Value ?? "?";
            await BroadcastOnline();
            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            Online.TryRemove(Context.ConnectionId, out _);
            await BroadcastOnline();
            await base.OnDisconnectedAsync(exception);
        }

        public async Task SendTeamMessage(string message)
        {
            if (string.IsNullOrWhiteSpace(message))
                return;
            message = message.Trim();
            if (message.Length > 300)
                message = message[..300];
            var name = Context.User?.FindFirst("fullName")?.Value ?? "?";
            await Clients.Group(Group).SendAsync("TeamMessage", name, message, DateTime.Now.ToString("HH:mm"));
        }

        private Task BroadcastOnline()
        {
            var names = Online.Values.Distinct().ToList();
            return Clients.Group(Group).SendAsync("OnlineUsers", names.Count, names);
        }
    }

    public static class AdminHubExtensions
    {
        public static Task Notify(this IHubContext<AdminHub> hub, string method, object payload)
        {
            return hub.Clients.Group(AdminHub.Group).SendAsync(method, payload);
        }
    }
}
