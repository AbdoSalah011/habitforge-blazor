namespace HabitForge.Models;

public class UserStats
{
    public string Username { get; set; } = "Forger";
    public int TotalPoints { get; set; } = 0;
    public int Level { get; set; } = 1;
    public List<string> UnlockedAchievementIds { get; set; } = new();
    public DateTime LastActiveDate { get; set; } = DateTime.Today;
    public bool IsDarkMode { get; set; } = true;

    public int PointsForNextLevel => Level * 100;
    public int PointsInCurrentLevel => TotalPoints - PointsForCurrentLevel;
    public int PointsForCurrentLevel
    {
        get
        {
            int pts = 0;
            for (int i = 1; i < Level; i++) pts += i * 100;
            return pts;
        }
    }

    public double LevelProgressPercent
    {
        get
        {
            double progress = (double)PointsInCurrentLevel / PointsForNextLevel * 100;
            return Math.Min(Math.Max(progress, 0), 100);
        }
    }

    public static int CalculateLevel(int totalPoints)
    {
        int level = 1;
        int threshold = 0;
        while (true)
        {
            threshold += level * 100;
            if (totalPoints < threshold) break;
            level++;
        }
        return level;
    }
}

public class Achievement
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Icon { get; set; } = string.Empty;
    public string Rarity { get; set; } = "Common"; // Common, Rare, Epic, Legendary
    public bool IsUnlocked { get; set; } = false;
    public DateTime? UnlockedAt { get; set; }
}

public class ToastMessage
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Message { get; set; } = string.Empty;
    public string Type { get; set; } = "success"; // success, info, warning, error
    public string Icon { get; set; } = "✓";
    public int DurationMs { get; set; } = 3000;
}
