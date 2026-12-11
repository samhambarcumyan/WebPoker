using PokerLibrary.Enums;
using PokerLibrary.Data;
using PokerLibrary.LinkedListForControlQuPlayer;
using System.ComponentModel.DataAnnotations.Schema;
namespace PokerLibrary;
public class Player
{
    public int id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public decimal? balance { get; set; }
    [NotMapped]
    public Card? First { get; set; }
    [NotMapped]
    public Card? Second { get; set; }
    [NotMapped]
    public bool next { get; set; } = false;
    public Player() { }
    public Player(string name, string surname, int balance)
    {
        FirstName = name;
        LastName = surname;
        this.balance = balance;
    }

    public void Fold(PlayersLinkedList temp, Player player)
    => temp.RemoveAsync(player);

    public void Check(PlayersLinkedList temp)
       => temp.MoveNext();

    public async Task<(decimal, string?)> Raize(Player temp, decimal money, Table? table, HandStage? stage)
    {
        if (table is null)
            return (0m, "Invalid table");
        if (stage is null)
            return (0m, "Invalid stage");

        if (temp.balance < money)
            return (0m, "Insufficient funds");

        temp.balance -= money;
        await DbManager.AddBet(table.Id, temp.id, money, stage);
        return (money, null);
    }
    public async Task<(decimal, string?)> AllIn(Player temp, Table? table, HandStage? stage)
    {
        if (temp.balance is null)
            return (0m, "Insufficient funds");
        if (stage is null)
            return (0m, "Invalid hand stage");
        if (table is null)
            return (0m, "Invalid table");
        decimal amount = (decimal)temp.balance;
        temp.balance = 0;
        await DbManager.AddBet(table.Id, temp.id, amount, stage);
        return (amount, null);
    }

    public async Task<(decimal, string?)> BetAsync(Player temp, Table? table, HandStage? stage, decimal money = 50)
    {
        if (money < 0)
            return (0m, "Invalid bet amount");
        if (temp.balance is null or <= 0)
            return (0m, "Insufficient funds");
        if (table is null)
            return (0m, "Invalid table");


        temp.balance -= money;
        var (success, error) = await DbManager.AddBet(table.Id, temp.id, money, stage);
        if (!success)
            return (0m, error);

        return (money, null);
    }

    public async Task<(decimal?, string?)> Call(Player temp, Table? table, HandStage? stage, BettingRound? bettingRound)
    {
        if (bettingRound is null)
            return (0m, "Invalid betting round");
        if (table is null)
            return (0m, "Invalid table");

        bettingRound.CurrentBet = await bettingRound.GetCurrentBet(table.Id, stage);

        await DbManager.AddBet(table.Id, temp.id, bettingRound.CurrentBet, stage);
        return (bettingRound.CurrentBet, null);
    }
}