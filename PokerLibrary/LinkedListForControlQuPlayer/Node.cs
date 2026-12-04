namespace PokerLibrary.LinkedListForControlQuPlayer;

public class Node
{
    public Player Value { get; set; }
    public Node? Next { get; set; }
    public Node(Player value) => Value = value;
}

