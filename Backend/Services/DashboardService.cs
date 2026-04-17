using Microsoft.EntityFrameworkCore;
using Backend.Data;
using Backend.DTOs;
using Backend.Models;
using Backend.Hubs;

namespace Backend.Services;

public class DashboardService
{
    private readonly AppDbContext _context;

    public DashboardService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<DashboardDto> GetDashboardAsync(int accountId)
    {
        var today = DateTime.UtcNow.Date;
        var todayEnd = today.AddDays(1);

        var data = await _context.AccountBots
            .Where(b => b.AccountId == accountId)
            .Select(b => new
            {
                BotId = b.Id,
                BotName = b.Name,
                Status = b.Status,
                Positions = b.Positions.Select(p => new
                {
                    p.Symbol,
                    p.PnL,
                    p.ClosedAt,
                    p.OpenedAt,
                    p.AccountBotId
                })
            })
            .ToListAsync();

        var allPositions = data.SelectMany(d => d.Positions).ToList();
        var openPositions = allPositions.Where(p => p.ClosedAt == null).ToList();
        var todayPositions = allPositions.Where(p => p.OpenedAt >= today && p.OpenedAt < todayEnd && p.ClosedAt != null).ToList();
        var lastClosed = todayPositions.OrderByDescending(p => p.ClosedAt).FirstOrDefault();

        var botDict = data.ToDictionary(d => d.BotId);

        return new DashboardDto
        {
            RunningBots = data.Count(d => d.Status == "Running"),
            TotalBots = data.Count,
            OpenPositions = openPositions.Count,
            TodayPnL = todayPositions.Sum(p => p.PnL),
            Wins = todayPositions.Count(p => p.PnL > 0),
            Losses = todayPositions.Count(p => p.PnL < 0),
            LastClosedPosition = lastClosed == null ? null : new LastPositionDto
            {
                Symbol = lastClosed.Symbol,
                BotName = botDict.TryGetValue(lastClosed.AccountBotId, out var bot) ? bot.BotName : "",
                PnL = lastClosed.PnL,
                ClosedAt = lastClosed.ClosedAt!.Value
            }
        };
    }

    public async Task<Position> OpenPositionAsync(int accountBotId, string symbol)
    {
        var bot = await _context.AccountBots.FindAsync(accountBotId);
        if (bot == null) throw new Exception("Bot not found");

        var position = new Position
        {
            AccountBotId = accountBotId,
            Symbol = symbol,
            OpenedAt = DateTime.UtcNow
        };

        _context.Positions.Add(position);
        await _context.SaveChangesAsync();

        position.AccountBot = bot;
        return position;
    }

    public async Task<Position> ClosePositionAsync(int positionId, decimal pnl)
    {
        var position = await _context.Positions
            .Include(p => p.AccountBot)
            .FirstOrDefaultAsync(p => p.Id == positionId);

        if (position == null) throw new Exception("Position not found");

        position.PnL = pnl;
        position.ClosedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        return position;
    }
}
