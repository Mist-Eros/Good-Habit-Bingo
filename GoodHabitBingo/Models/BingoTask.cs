namespace GoodHabitBingo.Models;

public class BingoTask
{
    public string Text { get; set; } = "";
    public string Difficulty { get; set; } = "";
    public string Color => Difficulty switch
    {
        "Easy" => "#4CAF50",
        "Medium" => "#FFEB3B",
        "Hard" => "#FF9800",
        "Challenging" => "#F44336",
        _ => "#ccc"
    };
}