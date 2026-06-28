using HabitForge.Models;

namespace HabitForge.Services;

public class HabitService
{
    private readonly LocalStorageService _storage;
    private readonly GamificationService _gamification;
    private readonly ToastService _toast;

    public List<Habit> Habits { get; private set; } = new();
    public bool IsLoaded { get; private set; } = false;

    public event Action? OnChange;

    public HabitService(LocalStorageService storage, GamificationService gamification, ToastService toast)
    {
        _storage = storage;
        _gamification = gamification;
        _toast = toast;
    }

    public async Task InitializeAsync()
    {
        Habits = await _storage.GetHabitsAsync();
        await _gamification.InitializeAsync();
        IsLoaded = true;
        NotifyStateChanged();
    }

    public async Task AddHabitAsync(Habit habit)
    {
        habit.Order = Habits.Count;
        Habits.Add(habit);
        await SaveAsync();
        _toast.Show($"Habit '{habit.Name}' created! 🎯", "success");
        NotifyStateChanged();
    }

    public async Task UpdateHabitAsync(Habit updated)
    {
        var index = Habits.FindIndex(h => h.Id == updated.Id);
        if (index >= 0)
        {
            Habits[index] = updated;
            await SaveAsync();
            NotifyStateChanged();
        }
    }

    public async Task DeleteHabitAsync(string id)
    {
        var habit = Habits.FirstOrDefault(h => h.Id == id);
        if (habit != null)
        {
            Habits.Remove(habit);
            await SaveAsync();
            _toast.Show($"Habit removed", "info");
            NotifyStateChanged();
        }
    }

    public async Task ToggleCompletionAsync(string habitId)
    {
        var habit = Habits.FirstOrDefault(h => h.Id == habitId);
        if (habit == null) return;

        var today = DateTime.Today.ToString("yyyy-MM-dd");
        var wasCompleted = habit.IsCompletedToday;

        if (wasCompleted)
        {
            habit.CompletionHistory[today] = false;
            _gamification.Stats.TotalPoints = Math.Max(0, _gamification.Stats.TotalPoints - habit.Points);
            _toast.Show($"-{habit.Points} pts removed", "warning");
        }
        else
        {
            habit.CompletionHistory[today] = true;
            int oldLevel = _gamification.Stats.Level;
            await _gamification.AddPointsAsync(habit.Points, habit.Name);

            int streak = habit.CurrentStreak;
            if (streak > 0 && streak % 7 == 0)
                _toast.Show($"🔥 {streak}-day streak on '{habit.Name}'!", "success");
        }

        await SaveAsync();
        await _gamification.CheckAchievementsAsync(Habits);
        NotifyStateChanged();
    }

    public int GetTotalStreakToday()
    {
        return Habits.Where(h => h.IsCompletedToday).Sum(h => h.CurrentStreak);
    }

    public int GetCompletedTodayCount() => Habits.Count(h => h.IsCompletedToday);

    public int GetBestStreakAcrossHabits() => Habits.Any() ? Habits.Max(h => h.LongestStreak) : 0;

    public List<(string Date, int Count)> GetWeeklyCompletionData()
    {
        var result = new List<(string, int)>();
        for (int i = 6; i >= 0; i--)
        {
            var date = DateTime.Today.AddDays(-i);
            var key = date.ToString("yyyy-MM-dd");
            var count = Habits.Count(h => h.CompletionHistory.TryGetValue(key, out var v) && v);
            result.Add((date.ToString("ddd"), count));
        }
        return result;
    }

    private async Task SaveAsync()
    {
        await _storage.SaveHabitsAsync(Habits);
        await _storage.SaveUserStatsAsync(_gamification.Stats);
    }

    private void NotifyStateChanged() => OnChange?.Invoke();
}
