using HabitForge.Models;

namespace HabitForge.Services;

public class ToastService
{
    public List<ToastMessage> Toasts { get; private set; } = new();
    public event Action? OnChange;

    public void Show(string message, string type = "success", int durationMs = 3500)
    {
        var icons = new Dictionary<string, string>
        {
            { "success", "✓" }, { "info", "ℹ" }, { "warning", "⚠" },
            { "error", "✕" }, { "levelup", "🎉" }, { "achievement", "🏆" }
        };

        var toast = new ToastMessage
        {
            Message = message,
            Type = type,
            Icon = icons.TryGetValue(type, out var icon) ? icon : "✓",
            DurationMs = durationMs
        };

        Toasts.Add(toast);
        OnChange?.Invoke();

        _ = Task.Delay(durationMs + 500).ContinueWith(_ =>
        {
            Toasts.Remove(toast);
            OnChange?.Invoke();
        });
    }

    public void Dismiss(string id)
    {
        var toast = Toasts.FirstOrDefault(t => t.Id == id);
        if (toast != null)
        {
            Toasts.Remove(toast);
            OnChange?.Invoke();
        }
    }
}

public class ThemeService
{
    public bool IsDarkMode { get; private set; } = true;
    public event Action? OnThemeChanged;

    public void Toggle()
    {
        IsDarkMode = !IsDarkMode;
        OnThemeChanged?.Invoke();
    }

    public string ThemeClass => IsDarkMode ? "theme-dark" : "theme-light";
}
