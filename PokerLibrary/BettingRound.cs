using PokerLibrary.Data;
using PokerLibrary.Enums;
using PokerLibrary.LinkedListForControlQuPlayer;
namespace PokerLibrary;

public class BettingRound
{
    public decimal? CurrentBet { get; set; } = 0;
    private readonly PlayersLinkedList _playersLinkedList;
    public BettingRound(PlayersLinkedList playersLinkedList)
    {
        _playersLinkedList = playersLinkedList;
    }
    public Task<decimal?> GetCurrentBet(int handId, HandStage? stage)
        => DbManager.GetCurrentBet(handId, stage);
}


