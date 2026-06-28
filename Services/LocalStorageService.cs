using Blazored.LocalStorage;
using HabitForge.Models;
using System.Text.Json;

namespace HabitForge.Services;

public class LocalStorageService
{
    private readonly ILocalStorageService _localStorage;
    private const string HabitsKey = "habitforge_habits";
    private const string StatsKey = "habitforge_stats";

    public LocalStorageService(ILocalStorageService localStorage)
    {
        _localStorage = localStorage;
    }

    public async Task<List<Habit>> GetHabitsAsync()
    {
        try
        {
            var habits = await _localStorage.GetItemAsync<List<Habit>>(HabitsKey);
            return habits ?? new List<Habit>();
        }
        catch { return new List<Habit>(); }
    }

    public async Task SaveHabitsAsync(List<Habit> habits)
    {
        await _localStorage.SetItemAsync(HabitsKey, habits);
    }

    public async Task<UserStats> GetUserStatsAsync()
    {
        try
        {
            var stats = await _localStorage.GetItemAsync<UserStats>(StatsKey);
            return stats ?? new UserStats();
        }
        catch { return new UserStats(); }
    }

    public async Task SaveUserStatsAsync(UserStats stats)
    {
        await _localStorage.SetItemAsync(StatsKey, stats);
    }
}
