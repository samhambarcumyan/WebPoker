namespace PokerLibrary;

public static class HandValue
{
    public static readonly string[] Names = ["High card", "Pair", "Two pair", "Three of a kind", "Straight", "Flush", "Full house", "Four of a kind", "Straight flush"];
    // Seven cards contain 21 distinct five-card subsets.
    public static int Best(Card[] cards)
    {
        int best = 0;
        for (int i = 0; i < 7; i++)
            for (int j = i + 1; j < 7; j++)
                best = Math.Max(best, Score(cards.Where((_, n) => n != i && n != j).ToArray()));
        return best;
    }

    private static int Score(Card[] cards)
    {
        var ranks = cards.Select(c => (int)c.number + 2).OrderDescending().ToArray();
        var groups = ranks.GroupBy(n => n).OrderByDescending(g => g.Count()).ThenByDescending(g => g.Key).ToArray();
        bool flush = cards.All(c => c.suids == cards[0].suids);
        int straight = 0;
        if (groups.Length == 5)
        {
            if (ranks[0] - ranks[4] == 4) straight = ranks[0];
            else if (ranks.SequenceEqual(new[] {14,5,4,3,2})) straight = 5;
        }
        int kind = (groups[0].Count(), groups[1].Count()) switch
        {
            _ when flush && straight > 0 => 8, (4, _) => 7, (3, 2) => 6,
            _ when flush => 5, _ when straight > 0 => 4, (3, _) => 3,
            (2, 2) => 2, (2, _) => 1, _ => 0
        };
        var kickers = straight > 0 ? new[]{straight} : groups.Select(g => g.Key).ToArray();
        int score = kind;
        for (int i = 0; i < 5; i++) score = score * 16 + (i < kickers.Length ? kickers[i] : 0);
        return score;
    }
}
