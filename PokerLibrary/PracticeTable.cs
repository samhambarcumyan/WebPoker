using PokerLibrary.Enums;
using PokerLibrary.LinkedListForControlQuPlayer;

namespace PokerLibrary;

// One shared, heads-up table. All reads and moves run inside the controller's table lock.
public sealed class PracticeTable
{
    private sealed class Seat(int id, string name)
    {
        public Player Player { get; } = new() { id = id, FirstName = name };
        public int Stack = 1000, Bet;
        public bool Pending, Ready;
        public DateTime Seen = DateTime.UtcNow;
    }
    private readonly List<Seat> seats = [];
    private PokerGame? game;
    private Table board = new();
    private int button = -1, actor = -1, pot, minRaise = 20, version, hand;
    private bool reveal;
    private string message = "Take a seat to play.";
    private int Target => seats.Max(s => s.Bet);
    private int Cap => seats.Min(s => s.Bet + s.Stack);
    private bool Playing => actor >= 0;
    private int Index(int id) => seats.FindIndex(s => s.Player.id == id);
    private void Pay(Seat seat, int amount)
    {
        seat.Stack -= amount;
        seat.Bet += amount;
        pot += amount;
    }
    private void Leave(int i)
    {
        if (Playing) Award(1-i, "Opponent left");
        seats.RemoveAt(i);
        seats.RemoveAll(s => s.Player.id == 0);
        foreach (var s in seats) s.Ready = false;
        actor = button = -1;
        game = null;
        board = new();
        reveal = false;
        message = "Waiting for the next hand.";
        version++;
    }
    public object Visit(int id, string name, string? move, int amount, int expected)
    {
        for(int i = seats.Count-1; i >= 0; i--)
            if (i < seats.Count && seats[i].Player.id != 0 && DateTime.UtcNow - seats[i].Seen > TimeSpan.FromMinutes(3)) Leave(i);
        int index = Index(id);
        if (index >= 0) seats[index].Seen = DateTime.UtcNow;
        if (move is not null)
        {
            if (expected != version) throw new InvalidOperationException("The table changed. Please try again.");
            if (move == "join" && index < 0 && seats.Count < 2)
            {
                seats.Add(new Seat(id, name));
                message = "Waiting for players to ready up.";
            }
            else if (index < 0) throw new InvalidOperationException("Seat unavailable.");
            else if (move == "leave") Leave(index);
            else if (move == "practice" && seats.Count == 1)
            {
                seats.Add(new Seat(0,"House bot"){ Ready = true });
                seats[index].Ready = true;
                Start();
            }
            else if (move == "ready" && !Playing)
            {
                seats[index].Ready = true;
                if (seats.Count == 2 && seats.All(s => s.Ready)) Start();
            }
            else if (Playing && index == actor) Act(move, amount);
            else throw new InvalidOperationException("That action is unavailable.");
            while (Playing && seats[actor].Player.id == 0)
            {
                int due = Target - seats[actor].Bet;
                Act(due > 0 ? "call" : "check", 0);
            }
            version++;
        }
        index = Index(id);
        bool turn = Playing && index == actor;
        return new {
            version, hand, stage = Playing ? game!.stage.ToString() : hand > 0 && game != null ? "Finished" : "Waiting",
            message, pot, mine = index, actor, button, turn, minRaiseTo = Playing ? Math.Min(Cap, Target + minRaise) : 0,
            maxRaiseTo = Playing ? Cap : 0, canRaise = turn && Cap > Target, call = turn ? Target-seats[index].Bet : 0,
            board = board.cardsForTeable.Select(Code).ToArray(),
            seats = seats.Select((s,i) => new {name=s.Player.FirstName, s.Stack, s.Bet, s.Ready,
                cards = game != null && (i == index || reveal) && s.Player.First != null
                    ? new[]{Code(s.Player.First), Code(s.Player.Second!)} : Array.Empty<string>() }).ToArray()
        };
    }
    private static string Code(Card c) => "23456789TJQKA"[(int)c.number].ToString()+(char)c.suids;
    private void Start()
    {
        board = new();
        var ring = new PlayersLinkedList();
        foreach (var s in seats)
        {
            if (s.Stack < 20) s.Stack = 1000;
            s.Player.balance = s.Stack;
            ring.Add(s.Player);
            s.Ready = s.Player.id == 0;
            s.Pending = true;
            s.Bet = 0;
        }
        game = new PokerGame(ring);
        game.StartHand();
        hand++;
        button = (button+1)%2;
        actor = button;
        reveal = false;
        minRaise = 20;
        Pay(seats[button],10);
        Pay(seats[1-button],20);
        message = "Blinds posted.";
    }
    private void Act(string move, int amount)
    {
        var s = seats[actor];
        var other = seats[1-actor];
        int due = Target-s.Bet;
        switch(move)
        {
            case "fold": Award(1-actor,"Fold"); return;
            case "call" when due > 0: Pay(s,due); break;
            case "check" when due == 0: break;
            case "raise" when amount > Target && amount <= Cap && (amount >= Target+minRaise || amount == Cap):
                minRaise = Math.Max(minRaise,amount-Target);
                Pay(s,amount-s.Bet);
                other.Pending = true;
                break;
            default: throw new InvalidOperationException("Illegal bet or action.");
        }
        message = $"{s.Player.FirstName} · {move}";
        s.Pending = false;
        if (other.Pending && other.Stack > 0 && (s.Stack > 0 || other.Bet < s.Bet))
        {
            actor = 1-actor;
            return;
        }
        do
        {
            game!.AdvanceStage(board);
            if (game.stage == HandStage.Showdown)
            {
                reveal = true;
                var scores = seats.Select(x => HandValue.Best([x.Player.First!, x.Player.Second!, ..board.cardsForTeable])).ToArray();
                Award(scores[0]==scores[1] ? -1 : scores[0]>scores[1] ? 0 : 1, HandValue.Names[scores.Max() >> 20]);
                return;
            }
        } while (seats.Any(x=>x.Stack==0));
        foreach(var seat in seats){ seat.Bet=0; seat.Pending=true; }
        minRaise=20;
        actor=1-button;
    }
    private void Award(int winner,string reason)
    {
        if(winner < 0)
        {
            seats[0].Stack += pot/2;
            seats[1].Stack += pot-pot/2;
            message=$"Split pot · {pot} chips · {reason}";
        }
        else
        {
            seats[winner].Stack += pot;
            message=$"{seats[winner].Player.FirstName} wins {pot} · {reason}";
        }
        actor=-1; pot=0;
        foreach(var s in seats) s.Bet=0;
    }
}
