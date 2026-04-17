namespace Backend.Models;

public class Account
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public List<AccountBot> Bots { get; set; } = new();
}

public class AccountBot
{
    public int Id { get; set; }
    public int AccountId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Status { get; set; } = "Idle";
    public DateTime CreatedAt { get; set; }
    public Account? Account { get; set; }
    public List<Position> Positions { get; set; } = new();
}

public class Position
{
    public int Id { get; set; }
    public int AccountBotId { get; set; }
    public string Symbol { get; set; } = string.Empty;
    public decimal PnL { get; set; }
    public DateTime OpenedAt { get; set; }
    public DateTime? ClosedAt { get; set; }
    public AccountBot? AccountBot { get; set; }
}
