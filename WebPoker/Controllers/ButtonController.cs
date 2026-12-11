using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebPoker.RepositoryInterfaces;
using WebPoker.Models;
using PokerLibrary;

namespace WebPoker.Controllers;

[ApiController, Authorize, Route("api/table")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public class ButtonController(PracticeTable table, IPlayerUpdater players) : ControllerBase
{
    public record Move(string Action, int Version, int Amount = 0);
    [HttpGet] public Task<IActionResult> State() => Visit(null);
    [HttpPost] public Task<IActionResult> Play(Move move) => Visit(move);

    private async Task<IActionResult> Visit(Move? move)
    {
        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out int id)) return Unauthorized();
        var player = await players.FindForUpdateAsync(id);
        if (player == null || player.AccountStatus == AccountStatus.Blocked) return Forbid();
        lock(table)
        {
            try { return Ok(table.Visit(id, player.Nickname ?? "Player", move?.Action, move?.Amount ?? 0, move?.Version ?? 0)); }
            catch(InvalidOperationException e) { return Conflict(new { error = e.Message }); }
        }
    }
}
