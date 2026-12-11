using PokerLibrary.Enums;
using Microsoft.EntityFrameworkCore;
namespace PokerLibrary.Data;

public static class DbManager
{
    public static async Task<(int, string?)> GetTableIdByHandId(int handId)
    {
        using (var db = new Context())
        {
            var hand = await db.pokerHand.FindAsync(handId);
            if (hand is null)
                return (0, "Hand not found");
            return (hand.TableId, null);
        }
    }

    public static async Task<(Player? , string?)> SearchPlayerById(int id)
    {
        using (var db = new Context())
        {
            var player = await db.player.FindAsync(id);
            if (player is null)
                return (null, "Player not found");
            return (player, null);
        }
    }

    public static async Task<(bool Success,string? Error)> AddBet(int handId
        , int playerId, decimal? amount, HandStage? stage)
    {
        try
        {
            if (amount <= 0)
                throw new ArgumentOutOfRangeException(nameof(amount), "No Money");
            using (Context db = new Context())
            {

                if (await db.pokerHand.FindAsync(handId) == null)
                    throw new ArgumentOutOfRangeException(nameof(handId), "No Hand");

                if (await db.player.FindAsync(playerId) == null)
                    throw new ArgumentOutOfRangeException(nameof(playerId), "No Player");

                if (stage is null)
                    throw new ArgumentOutOfRangeException(nameof(stage), "No Stage");
                if (amount is null)
                    throw new ArgumentOutOfRangeException(nameof(amount), "No Money");
                var bet = new Bet()
                {
                    HandId = handId,
                    PlayerId = playerId,
                    Amount = amount.Value,
                    Stage = (HandStage)stage
                };
                await db.bet.AddAsync(bet);
                await db.SaveChangesAsync();
            }
            return (true, null);
        }
        catch (Exception ex)
        {
            return (false, ex.Message);
        }
    }

    public static async Task<decimal?> GetCurrentBet(int handId, HandStage? stage)
    {
        using (Context db = new Context())
        {
            return await db.bet
                    .Where(b => b.HandId == handId && b.Stage == stage)
                    .GroupBy(b => b.PlayerId)
                    .Select(g => g.Sum(b => b.Amount))
                    .OrderByDescending(total => total)
                    .FirstOrDefaultAsync();
        }
    }

    public static async Task<(List<Player>?, string?)> GetPlayerFromDb(int tableId)
    {
        using (Context db = new Context())
        {
            try
            {
                Table? table = await db.table.FindAsync(tableId);
                if (table == null)
                    throw new ArgumentOutOfRangeException(nameof(tableId), "No Table");

               await db.Entry(table)
              .Collection(nameof(table.player))
              .LoadAsync();

                List<Player> playerInThisGame = new List<Player>(table.player);
                return (playerInThisGame, null);
            }
            catch (Exception ex)
            {
                return (null, ex.Message);
            }
        }
    }

    public static async Task AddPlayerToDatabase(string FirstName, string LastName, decimal Balance, int id)
    {
        using (var db = new Context())
        {
            var player = new Player(FirstName, LastName, 1500);
            db.player.Add(player);
            await db.SaveChangesAsync();
        }
    }

    public static async Task BalanceToUpFromDb(int id, decimal money)
    {
        using (var db = new Context())
        {
            var player = await db.player.FindAsync(id);
            if (player == null)
                throw new ArgumentException("NO PLAYER");
            else
            {
                player.balance += Math.Abs(money);
               await db.SaveChangesAsync();
            }
        }
    }

    public static async Task RemoveMoneyFromBalanceFromDb(int id, decimal money)
    {
        try
        {
            if (money <= 0)
                throw new ArgumentException("Money must be greater than 0");
            using (var db = new Context())
            {
                var player = await db.player.FindAsync(id);
                if (player == null)
                    throw new ArgumentException("NO Player");
                if (player.balance < money)
                    throw new ArgumentException("NO MONEY");
                else
                {
                    player.balance -= Math.Abs(money);
                    await db.SaveChangesAsync();
                }
            }
        }
        catch (Exception ex)
        {
            throw new ArgumentException(ex.Message);
        }
    }

    public static async Task<List<Player>> GetAllPlayer()
    {
        using (var db = new Context())
        {
            return await db.player.ToListAsync();
        }
    }

    public static async Task<bool> RemovePlayerFromDb(int id)
    {
        using (var db = new Context())
        {
            var player = await db.player.FindAsync(id);
            if (player is null)
                return false;

            db.player.Remove(player);
            await db.SaveChangesAsync();
        }
        return true;
    }
}

