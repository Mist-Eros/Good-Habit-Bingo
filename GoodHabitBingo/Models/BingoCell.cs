namespace GoodHabitBingo.Models;
public class BingoCell
{
    public BingoTask Task { get; set; } = new();
    public bool IsCompleted { get; set; } = false;
}