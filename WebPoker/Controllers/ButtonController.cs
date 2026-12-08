using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel;
using PokerLibrary;
using PokerLibrary.Data;
using WebPoker.DataBaseContext;
using WebPoker.Models;
using WebPoker.PatchRequests;
using WebPoker.PostRecord;
using PokerLibrary.LinkedListForControlQuPlayer;
using PokerLibrary.Enums;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using WebPoker.Repository;
using WebPoker.RepositoryInterfaces;
using WebPoker.LogInRequest;
using Microsoft.AspNetCore.Authorization;
using Player = WebPoker.Models.Player;
using Microsoft.Extensions.Caching.Memory;
namespace WebPoker.Controllers
{
    public class ButtonController : ControllerBase
    {
        private readonly PlayersLinkedList _playerQueue;
        private readonly IMemoryCache _cache;

        public ButtonController(PlayersLinkedList playerQueue, IMemoryCache cache)
        {
            _playerQueue = playerQueue;
            _cache = cache;
        }

        [HttpPost("{handId:int}/fold")]
        public async Task<IActionResult> ButtonFold
            (int handId, [FromBody] PokerLibrary.Player player)
        {
            player.Fold(_playerQueue, player);
            return Ok();
        }

        [HttpPost("{handId:int}/check")]
        public async Task<IActionResult> ButtonCheck
            (int handId, [FromBody] PokerLibrary.Player player, PlayersLinkedList playerQueue)
        {
            player.Check(playerQueue);
            return Ok();
        }

        [HttpPost("{handId:int}/raise")]
        public async Task<IActionResult> ButtonRaise
            (int handId, [FromBody] PokerLibrary.Player player, PlayersLinkedList playerQueue, [FromBody] decimal amount)
        {
            if (amount is 0 or < 0)
                return BadRequest("Invalid raise amount.");

            var (tableId, error) = await DbManager.GetTableIdByHandId(handId);
            if (error is not null)
                return BadRequest(error);

            Table? table = await new Context().table.FindAsync(tableId);
            if (table is null)
                return BadRequest("Table not found.");
            var stage = _cache.Get<HandStage>($"HandStage_{handId}");

            var (betAmount, raizeError) = await player.Raize(player, amount, table, stage);
            if (error is not null)
                return BadRequest(error);
            return Ok(new { BetAmount = betAmount });
        }
        [HttpPost("{handId:int}/all-in")]
        public async Task<IActionResult> ButtonAllIn(int handId, [FromBody] PokerLibrary.Player player)
        {
            var (tableId, error) = await DbManager.GetTableIdByHandId(handId);
            if (error is not null)
                return BadRequest(error);

            var table = await new Context().table.FindAsync(tableId);
            if (table is null)
                return BadRequest("Table not found."); 

            var stage = _cache.Get<HandStage>($"HandStage_{handId}");

            var (amount, AllInError) = await player.AllIn(player, table, stage);
            if (AllInError is not null)
                return BadRequest(AllInError);

            return Ok(new { Amount = amount });
        }
    }
}