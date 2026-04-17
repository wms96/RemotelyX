using Microsoft.AspNetCore.SignalR;

namespace Backend.Hubs;

public class DashboardHub : Hub
{
    public async Task JoinAccountGroup(int accountId)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, $"account_{accountId}");
    }

    public async Task LeaveAccountGroup(int accountId)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"account_{accountId}");
    }
}

public class PositionOpenedEvent
{
    public string Symbol { get; set; } = string.Empty;
    public string BotName { get; set; } = string.Empty;
}

public class PositionClosedEvent
{
    public string Symbol { get; set; } = string.Empty;
    public string BotName { get; set; } = string.Empty;
    public decimal Pnl { get; set; }
}
