using HabitForge.Models;

namespace HabitForge.Services;

public class GamificationService
{
    private readonly LocalStorageService _storage;
    private readonly ToastService _toast;

    public UserStats Stats { get; private set; } = new();
    public List<Achievement> AllAchievements { get; private set; } = new();

    public event Action? OnLevelUp;
    public event Action<Achievement>? OnAchievementUnlocked;

    public GamificationService(LocalStorageService storage, ToastService toast)
    {
        _storage = storage;
        _toast = toast;
        InitAchievements();
    }

    public async Task InitializeAsync()
    {
        Stats = await _storage.GetUserStatsAsync();
        Stats.Level = UserStats.CalculateLevel(Stats.TotalPoints);

        // Mark unlocked achievements
        foreach (var ach in AllAchievements)
            ach.IsUnlocked = Stats.UnlockedAchievementIds.Contains(ach.Id);
    }

    public async Task AddPointsAsync(int points, string habitName)
    {
        int oldLevel = Stats.Level;
        Stats.TotalPoints += points;
        Stats.Level = UserStats.CalculateLevel(Stats.TotalPoints);

        _toast.Show($"+{points} pts — {habitName} ✓", "success");

        if (Stats.Level > oldLevel)
        {
            _toast.Show($"🎉 Level Up! You're now Level {Stats.Level}!", "levelup");
            OnLevelUp?.Invoke();
        }

        await _storage.SaveUserStatsAsync(Stats);
    }

    public async Task CheckAchievementsAsync(List<Habit> habits)
    {
        var toUnlock = new List<Achievement>();

        foreach (var ach in AllAchievements.Where(a => !a.IsUnlocked))
        {
            bool shouldUnlock = ach.Id switch
            {
                "first_completion" => habits.Any(h => h.TotalCompletions >= 1),
                "streak_3" => habits.Any(h => h.CurrentStreak >= 3),
                "streak_7" => habits.Any(h => h.CurrentStreak >= 7),
                "streak_14" => habits.Any(h => h.CurrentStreak >= 14),
                "streak_30" => habits.Any(h => h.CurrentStreak >= 30),
                "five_habits" => habits.Count >= 5,
                "total_50" => habits.Sum(h => h.TotalCompletions) >= 50,
                "total_100" => habits.Sum(h => h.TotalCompletions) >= 100,
                "points_500" => Stats.TotalPoints >= 500,
                "points_1000" => Stats.TotalPoints >= 1000,
                "level_5" => Stats.Level >= 5,
                "level_10" => Stats.Level >= 10,
                "perfect_week" => habits.Any(h => h.GetWeeklyCompletions().All(c => c)),
                _ => false
            };

            if (shouldUnlock)
                toUnlock.Add(ach);
        }

        foreach (var ach in toUnlock)
        {
            ach.IsUnlocked = true;
            ach.UnlockedAt = DateTime.UtcNow;
            Stats.UnlockedAchievementIds.Add(ach.Id);
            _toast.Show($"🏆 Achievement: {ach.Name}", "achievement");
            OnAchievementUnlocked?.Invoke(ach);
        }

        if (toUnlock.Any())
            await _storage.SaveUserStatsAsync(Stats);
    }

    private void InitAchievements()
    {
        AllAchievements = new List<Achievement>
        {
            new() { Id = "first_completion", Name = "First Step", Description = "Complete your first habit", Icon = "🌱", Rarity = "Common" },
            new() { Id = "streak_3", Name = "On a Roll", Description = "Achieve a 3-day streak", Icon = "🔥", Rarity = "Common" },
            new() { Id = "streak_7", Name = "Week Warrior", Description = "Achieve a 7-day streak", Icon = "⚡", Rarity = "Rare" },
            new() { Id = "streak_14", Name = "Fortnight Force", Description = "Achieve a 14-day streak", Icon = "💪", Rarity = "Rare" },
            new() { Id = "streak_30", Name = "Iron Will", Description = "Achieve a 30-day streak", Icon = "🛡️", Rarity = "Legendary" },
            new() { Id = "five_habits", Name = "Habit Collector", Description = "Create 5 habits", Icon = "📚", Rarity = "Common" },
            new() { Id = "total_50", Name = "Half Century", Description = "Complete 50 total habits", Icon = "🎯", Rarity = "Rare" },
            new() { Id = "total_100", Name = "Centurion", Description = "Complete 100 total habits", Icon = "💯", Rarity = "Epic" },
            new() { Id = "points_500", Name = "Point Hoarder", Description = "Earn 500 total points", Icon = "💎", Rarity = "Rare" },
            new() { Id = "points_1000", Name = "Millionaire Mind", Description = "Earn 1000 total points", Icon = "👑", Rarity = "Epic" },
            new() { Id = "level_5", Name = "Rising Star", Description = "Reach Level 5", Icon = "⭐", Rarity = "Rare" },
            new() { Id = "level_10", Name = "Habit Master", Description = "Reach Level 10", Icon = "🌟", Rarity = "Legendary" },
            new() { Id = "perfect_week", Name = "Perfect Week", Description = "Complete a habit every day for 7 days", Icon = "✨", Rarity = "Epic" },
        };
    }
}
