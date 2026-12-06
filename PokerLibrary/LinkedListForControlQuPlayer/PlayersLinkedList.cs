using PokerLibrary.Data;
namespace PokerLibrary.LinkedListForControlQuPlayer;

public class PlayersLinkedList
{
    public Node? Head { get; private set; }
    public Node? Tail { get; private set; }
    public Node? Current { get; private set; }
    public int Count { get; private set; }

    #region Add

    public void Add(Player player)
    {
        if (player is null)
            return;

        var node = new Node(player);
        if (Head is null)
        {

            Head = node;
            Tail = node;
            Current = node;
            node.Next = node;
            Count++;
            return;
        }
        if (Tail is not null)
        {
            Tail.Next = node;
            node.Next = Head;
            Tail = node;
            Count++;
        }
    }

    #endregion
    public void RefreshLinkedList(Table table)
    {
        Head = null;
        Tail = null;
        Current = null;
        Count = 0;
        string? error;
        for (int i = 0; i < table.playersLocations.Count; i++)
        {
            int playerId = table.playersLocations[i];
            List<Player>? playersFromDb = DbManager.GetPlayerFromDb(table.Id, out error);
            if (playersFromDb == null) continue;
            foreach (var player in playersFromDb)
            {
                if (playerId == player.id)
                {
                    Add(player);
                    break;
                }
            }
        }
        Current = Head;
    }
    public void MoveNext()
    {
        if (Current is not null)
            Current = Current.Next;
    }
    #region Remove
    public void Remove(Player player)
    {
        if (Count == 0)
            return;

        else if (Count == 1 && Head?.Value == player)
            Current = Head = Tail = null;

        else
        {

            if (Head?.Value == player)
            {
                Tail?.Next = Head.Next;
                Head = Head.Next;
            }

            else if (Tail?.Value == player)
            {
                Node? temp = Head;
                while (temp?.Next != Tail)
                    temp = temp?.Next;

                temp.Next = Head;
                Tail = temp;
            }

            else
            {
                Node? temp = Tail;
                while (temp?.Next?.Value != player)
                    temp = temp?.Next;

                Node flag = temp.Next;
                temp.Next = flag.Next;
            }
        }

        Count--;
    }
    #endregion
}

