using System.Text.Json;
using GoodHabitBingo.Models;

namespace GoodHabitBingo.Services;

public class DataService
{
    private readonly string _filePath;
    private AppData _data = new();
    
    public string? CurrentUser { get; set; }

    public DataService()
    {
        _filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "data.json");
        Load();
    }

    public UserData GetOrCreateUser(string name)
    {
        if (!_data.Users.ContainsKey(name))
        {
            _data.Users[name] = new UserData();
            Save();
        }
        return _data.Users[name];
    }

    public void AddTaskDone()
    {
        if (CurrentUser == null) return;
        var stats = GetTodayStats();
        stats.TasksDone++;
        Save();
    }

    public void AddBingo()
    {
        if (CurrentUser == null) return;
        var stats = GetTodayStats();
        stats.Bingos++;
        Save();
    }

    public List<DailyStats> GetLast7Days()
    {
        if (CurrentUser == null) return new();
        var user = GetOrCreateUser(CurrentUser);
        var result = new List<DailyStats>();
        
        for (int i = 6; i >= 0; i--)
        {
            var date = DateTime.Now.AddDays(-i).ToString("yyyy-MM-dd");
            result.Add(user.DailyStats.ContainsKey(date) 
                ? user.DailyStats[date] 
                : new DailyStats());
        }
        return result;
    }

    public List<string> GetLast7DayLabels()
    {
        var labels = new List<string>();
        for (int i = 6; i >= 0; i--)
        {
            labels.Add(DateTime.Now.AddDays(-i).ToString("ddd dd/MM"));
        }
        return labels;
    }

    private DailyStats GetTodayStats()
    {
        var user = GetOrCreateUser(CurrentUser!);
        var today = DateTime.Now.ToString("yyyy-MM-dd");
        
        if (!user.DailyStats.ContainsKey(today))
        {
            user.DailyStats[today] = new DailyStats();
        }
        return user.DailyStats[today];
    }

    private void Load()
    {
        if (File.Exists(_filePath))
        {
            var json = File.ReadAllText(_filePath);
            _data = JsonSerializer.Deserialize<AppData>(json) ?? new AppData();
        }
    }

    private void Save()
    {
        var json = JsonSerializer.Serialize(_data, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(_filePath, json);
    }
}