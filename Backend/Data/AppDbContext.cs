using Microsoft.EntityFrameworkCore;
using Backend.Models;

namespace Backend.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Account> Accounts => Set<Account>();
    public DbSet<AccountBot> AccountBots => Set<AccountBot>();
    public DbSet<Position> Positions => Set<Position>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var today = DateTime.Today;
        var now = DateTime.Now;

        modelBuilder.Entity<Account>().HasData(
            new Account { Id = 1, Name = "Main Trading Account", CreatedAt = today }
        );

        modelBuilder.Entity<AccountBot>().HasData(
            new AccountBot { Id = 1, AccountId = 1, Name = "Iron Condor #1", Status = "Running", CreatedAt = today },
            new AccountBot { Id = 2, AccountId = 1, Name = "Iron Condor #2", Status = "Running", CreatedAt = today },
            new AccountBot { Id = 3, AccountId = 1, Name = "Straddle Bot", Status = "Running", CreatedAt = today },
            new AccountBot { Id = 4, AccountId = 1, Name = "Calendar Spread", Status = "Idle", CreatedAt = today },
            new AccountBot { Id = 5, AccountId = 1, Name = "Put Credit Spread", Status = "Idle", CreatedAt = today }
        );

        modelBuilder.Entity<Position>().HasData(
            new Position { Id = 1, AccountBotId = 1, Symbol = "SPX 5200 Call", PnL = 0, OpenedAt = today.AddHours(8), ClosedAt = today.AddHours(10) },
            new Position { Id = 2, AccountBotId = 1, Symbol = "SPX 5250 Put", PnL = 85.00m, OpenedAt = today.AddHours(8), ClosedAt = today.AddHours(10) },
            new Position { Id = 3, AccountBotId = 2, Symbol = "SPX 5300 Call", PnL = -45.00m, OpenedAt = today.AddHours(9), ClosedAt = today.AddHours(11) },
            new Position { Id = 4, AccountBotId = 2, Symbol = "SPX 5150 Put", PnL = 120.00m, OpenedAt = today.AddHours(9), ClosedAt = today.AddHours(11) },
            new Position { Id = 5, AccountBotId = 3, Symbol = "RUT 1800 Straddle", PnL = 65.00m, OpenedAt = today.AddHours(9), ClosedAt = today.AddHours(12) },
            new Position { Id = 6, AccountBotId = 3, Symbol = "SPX Weekly Straddle", PnL = -25.00m, OpenedAt = today.AddHours(10), ClosedAt = today.AddHours(13) },
            new Position { Id = 7, AccountBotId = 1, Symbol = "SPX 5350 Call", PnL = 0, OpenedAt = today.AddHours(11) },
            new Position { Id = 8, AccountBotId = 1, Symbol = "SPX 5100 Put", PnL = 0, OpenedAt = today.AddHours(11) },
            new Position { Id = 9, AccountBotId = 2, Symbol = "SPX Iron Condor", PnL = 0, OpenedAt = today.AddHours(12) },
            new Position { Id = 10, AccountBotId = 2, Symbol = "SPX Iron Condor #2", PnL = 0, OpenedAt = today.AddHours(12) },
            new Position { Id = 11, AccountBotId = 3, Symbol = "NDX Strangle", PnL = 0, OpenedAt = today.AddHours(13) },
            new Position { Id = 12, AccountBotId = 3, Symbol = "SPX Diagonal", PnL = 0, OpenedAt = today.AddHours(13) },
            new Position { Id = 13, AccountBotId = 1, Symbol = "SPX 5400 Call", PnL = 92.50m, OpenedAt = today.AddHours(10), ClosedAt = today.AddHours(14) },
            new Position { Id = 14, AccountBotId = 2, Symbol = "SPX 5050 Put", PnL = 75.00m, OpenedAt = today.AddHours(11), ClosedAt = today.AddHours(14) },
            new Position { Id = 15, AccountBotId = 3, Symbol = "RUT Put Spread", PnL = -25.00m, OpenedAt = today.AddHours(12), ClosedAt = today.AddHours(14) },
            new Position { Id = 16, AccountBotId = 1, Symbol = "SPX 5450 Call", PnL = 0, OpenedAt = today.AddHours(14) }
        );
    }
}
