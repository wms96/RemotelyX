using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Backend.Data;
using Backend.DTOs;
using Backend.Hubs;
using Backend.Services;

namespace Backend.Controllers;

[ApiController]
[Route("api")]
public class AccountController : ControllerBase
{
    private readonly DashboardService _dashboardService;
    private readonly AppDbContext _context;

    public AccountController(DashboardService dashboardService, AppDbContext context)
    {
        _dashboardService = dashboardService;
        _context = context;
    }

    [HttpGet("account/{accountId}/dashboard")]
    public async Task<ActionResult<DashboardDto>> GetDashboard(int accountId)
    {
        var dashboard = await _dashboardService.GetDashboardAsync(accountId);
        return Ok(dashboard);
    }

    [HttpGet("account/{accountId}/bots")]
    public async Task<ActionResult> GetAccountBots(int accountId)
    {
        var bots = await _context.AccountBots
            .Where(b => b.AccountId == accountId)
            .Select(b => new { id = b.Id, name = b.Name })
            .ToListAsync();
        return Ok(new { bots });
    }

    [HttpGet("account/{accountId}/positions/open")]
    public async Task<ActionResult> GetOpenPositions(int accountId)
    {
        var positions = await _context.Positions
            .Include(p => p.AccountBot)
            .Where(p => p.AccountBot!.AccountId == accountId && p.ClosedAt == null)
            .Select(p => new { id = p.Id, symbol = p.Symbol, botName = p.AccountBot!.Name })
            .ToListAsync();
        return Ok(new { positions });
    }
}

[ApiController]
[Route("api/position")]
public class PositionController : ControllerBase
{
    private readonly DashboardService _dashboardService;
    private readonly IHubContext<DashboardHub> _hubContext;

    public PositionController(DashboardService dashboardService, IHubContext<DashboardHub> hubContext)
    {
        _dashboardService = dashboardService;
        _hubContext = hubContext;
    }

    [HttpPost("open")]
    public async Task<ActionResult> OpenPosition([FromBody] OpenPositionRequest request)
    {
        var position = await _dashboardService.OpenPositionAsync(request.AccountBotId, request.Symbol);

        await _hubContext.Clients
            .Group($"account_{position.AccountBot!.AccountId}")
            .SendAsync("PositionOpened", new PositionOpenedEvent
            {
                Symbol = position.Symbol,
                BotName = position.AccountBot.Name
            });

        return Ok(position);
    }

    [HttpPost("close/{positionId}")]
    public async Task<ActionResult> ClosePosition(int positionId, [FromBody] ClosePositionRequest request)
    {
        var position = await _dashboardService.ClosePositionAsync(positionId, request.Pnl);

        await _hubContext.Clients
            .Group($"account_{position.AccountBot!.AccountId}")
            .SendAsync("PositionClosed", new PositionClosedEvent
            {
                Symbol = position.Symbol,
                BotName = position.AccountBot.Name,
                Pnl = position.PnL
            });

        return Ok(position);
    }
}
