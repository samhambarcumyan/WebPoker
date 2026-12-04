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
       => temp.Remove(player);

    public void Check(PlayersLinkedList temp)
       => temp.MoveNext();

    public decimal Raize(Player temp, decimal money, Table table, HandStage stage, out string? error)
    {
        error = string.Empty;
        try
        {
            if (temp.balance < money)
                throw new ArgumentException("No Money");
            else
            {
                temp.balance -= money;
                DbManager.AddBet(table.Id, temp.id, money, stage, out error);
                return money;
            }
        }
        catch (Exception ex)
        {
            error = ex.Message;
            return 0m;
        }
    }
    public decimal AllIn(Player temp, Table table, HandStage stage, out string? error)
    {
        error = string.Empty;
        try
        {
            if (temp.balance is null)
                throw new ArgumentException("No Money");
            else
            {
                decimal amount = (decimal)temp.balance;
                temp.balance = 0;
                DbManager.AddBet(table.Id, temp.id, amount, stage, out error);
                return amount;
            }
        }
        catch (Exception ex)
        {
            throw new ArgumentException(ex.Message);
        }
    }

    public decimal Bet(Player temp, Table table, HandStage stage, out string? error, decimal money = 50)
    {
        error = string.Empty;
        try
        {
            if (temp.balance < money || temp.balance < 0)
                throw new ArgumentException("No Money");
            else
            {
                temp.balance -= money;
                DbManager.AddBet(table.Id, temp.id, money, stage, out error);
                return money;
            }
        }
        catch (Exception ex)
        {
            error = ex.Message;
            return 0m;
        }
    }

    public decimal Call(Player temp, Table table, HandStage stage, BettingRound bettingRound)
    {
        bettingRound.CurrentBet = bettingRound.GetCurrentBet(table.Id, stage);
        DbManager.AddBet(table.Id, temp.id, bettingRound.CurrentBet, stage, out string? error);
        return bettingRound.CurrentBet;
    }
}