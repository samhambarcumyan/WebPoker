using PokerLibrary.Enums;
using PokerLibrary.LinkedListForControlQuPlayer;
namespace PokerLibrary;

public class Dealer
{
    Deck deck;
    public Dealer()
    {
        deck = new Deck();
    }
    public void Shaffle()
    {
        deck.Shaffle();
    }
    public void CradsForPlayer(PlayersLinkedList players)
    {
        deck.CardsForPlayer(players);
    }
    public void CardsForTable(Table temp, HandStage stage)
    {
        switch (stage)
        {
            case HandStage.PreFlop:
                deck.CardsForTable(temp, 3);
                break;
            case HandStage.Flop:
                deck.CardsForTable(temp, 1);
                break;
            case HandStage.Turn:
                deck.CardsForTable(temp, 1);
                break;
        }
    }

    public void ClearTable(Table temp)
    {
        deck.ClearTable(temp);
    }
    public void ClearCardInPlayers(PlayersLinkedList players)
    {
        deck.ClearCardInPlayers(players);
    }

}