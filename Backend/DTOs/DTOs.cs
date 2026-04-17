namespace Backend.DTOs;

public class DashboardDto
{
    public int RunningBots { get; set; }
    public int TotalBots { get; set; }
    public int OpenPositions { get; set; }
    public decimal TodayPnL { get; set; }
    public int Wins { get; set; }
    public int Losses { get; set; }
    public LastPositionDto? LastClosedPosition { get; set; }
}

public class LastPositionDto
{
    public string Symbol { get; set; } = string.Empty;
    public string BotName { get; set; } = string.Empty;
    public decimal PnL { get; set; }
    public DateTime ClosedAt { get; set; }
}

public class OpenPositionRequest
{
    public int AccountBotId { get; set; }
    public string Symbol { get; set; } = string.Empty;
}

public class ClosePositionRequest
{
    public decimal Pnl { get; set; }
}
