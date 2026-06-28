namespace HabitForge.Models;

public class Habit
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public HabitFrequency Frequency { get; set; } = HabitFrequency.Daily;
    public int Points { get; set; } = 10;
    public string Icon { get; set; } = "⭐";
    public string ColorHex { get; set; } = "#6366F1";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public int Order { get; set; } = 0;

    // Completion tracking: key = "yyyy-MM-dd"
    public Dictionary<string, bool> CompletionHistory { get; set; } = new();

    // Computed properties
    public bool IsCompletedToday => CompletionHistory.TryGetValue(DateTime.Today.ToString("yyyy-MM-dd"), out var val) && val;

    public int CurrentStreak
    {
        get
        {
            int streak = 0;
            var date = DateTime.Today;

            // If not completed today, start checking from yesterday
            if (!IsCompletedToday) date = date.AddDays(-1);

            while (true)
            {
                var key = date.ToString("yyyy-MM-dd");
                if (CompletionHistory.TryGetValue(key, out var completed) && completed)
                {
                    streak++;
                    date = date.AddDays(-1);
                }
                else break;
            }
            return streak;
        }
    }

    public int LongestStreak
    {
        get
        {
            if (!CompletionHistory.Any()) return 0;
            int maxStreak = 0, currentStreak = 0;
            var sortedDates = CompletionHistory
                .Where(kv => kv.Value)
                .Select(kv => DateTime.Parse(kv.Key))
                .OrderBy(d => d)
                .ToList();

            if (!sortedDates.Any()) return 0;

            currentStreak = 1;
            maxStreak = 1;
            for (int i = 1; i < sortedDates.Count; i++)
            {
                if ((sortedDates[i] - sortedDates[i - 1]).Days == 1)
                {
                    currentStreak++;
                    maxStreak = Math.Max(maxStreak, currentStreak);
                }
                else currentStreak = 1;
            }
            return maxStreak;
        }
    }

    public int TotalCompletions => CompletionHistory.Count(kv => kv.Value);

    public int TotalPointsEarned => TotalCompletions * Points;

    public List<bool> GetWeeklyCompletions()
    {
        var result = new List<bool>();
        for (int i = 6; i >= 0; i--)
        {
            var date = DateTime.Today.AddDays(-i).ToString("yyyy-MM-dd");
            result.Add(CompletionHistory.TryGetValue(date, out var val) && val);
        }
        return result;
    }
}

public enum HabitFrequency
{
    Daily,
    Weekly
}
