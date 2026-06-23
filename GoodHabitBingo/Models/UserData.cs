namespace GoodHabitBingo.Models;

public class UserData
{
    public Dictionary<string, DailyStats> DailyStats { get; set; } = new();
}

public class DailyStats
{
    public int TasksDone { get; set; }
    public int Bingos { get; set; }
}