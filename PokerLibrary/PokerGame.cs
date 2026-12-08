using PokerLibrary.Enums;
using PokerLibrary.LinkedListForControlQuPlayer;
namespace PokerLibrary;

public class PokerGame
{
    private readonly Dealer _dealer = new Dealer();
    public PlayersLinkedList Players { get; set; }
    public HandStage stage { get; private set; }
        = HandStage.Waiting;
    public decimal Pot { get; private set; }
    public BettingRound BettingRound { get; private set; }

    public PokerGame(PlayersLinkedList players)
    {
        Players = players;
        BettingRound = new BettingRound(players);
    }

    public bool PlayersValidation(out string? errorMessage)
    {
        errorMessage = string.Empty;
        if (Players.Count < 2)
        {
            errorMessage = "Players count must be more than 1";
            return false;
        }
        int count = Players.Count;
        Node? temp = Players.Head;

        for (int i = 0; i < count; i++)
        {
            if (temp is null)
            {
                errorMessage = "Players list is corrupted";
                return false;
            }

            var player = temp.Value;
            var next = temp.Next;

            if (player.balance is null or <= 0)
            {
                if (Players.Count is 2)
                {
                    errorMessage = "At least two players need a positive balance.";
                    return false;
                }
                if (Players.Current == temp)
                    Players.MoveNext();

                Players.RemoveAsync(player);
            }

            temp = next;
        }

        return true;
    }

    public void StartHand()
    {
        if (PlayersValidation(out string? errorMessage) == false)
        {
            stage = HandStage.Waiting;
            return;
        }
        _dealer.Shaffle();
        _dealer.CradsForPlayer(Players);
        stage = HandStage.PreFlop;



    }

    private void AdvanceStage(Table table)
    {
        switch (stage)
        {
            case HandStage.PreFlop:
                _dealer.CardsForTable(table, HandStage.PreFlop);
                stage = HandStage.Flop;
                break;
            case HandStage.Flop:
                _dealer.CardsForTable(table, HandStage.Flop);
                stage = HandStage.Turn;
                break;
            case HandStage.Turn:
                _dealer.CardsForTable(table, HandStage.Turn);
                stage = HandStage.River;
                break;
            case HandStage.River:
                _dealer.CardsForTable(table, HandStage.River);
                stage = HandStage.Showdown;
                break;
        }
    }
}
