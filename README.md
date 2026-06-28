# 🔥 HabitForge

> A modern, gamified habit tracker built with Blazor WebAssembly (.NET 8)

![HabitForge](https://img.shields.io/badge/Blazor-WebAssembly-512BD4?style=for-the-badge&logo=blazor)
![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?style=for-the-badge&logo=dotnet)
![License](https://img.shields.io/badge/license-MIT-green?style=for-the-badge)

---

## ✨ Features

### Core
- ✅ **Habit Management** — Create, edit, delete habits with custom icons, colors, frequency, and point values
- 🔥 **Streak System** — Consecutive day tracking with visual indicators and animations
- 📅 **Calendar View** — Monthly heatmap of habit completions
- 💾 **Local Storage** — All data persisted in browser storage via Blazored.LocalStorage

### Gamification
- ⭐ **Points System** — Earn points for every completed habit
- 🏅 **Level System** — Progressive XP-based leveling with animated progress bars
- 🏆 **13 Achievements** — Unlock badges across 4 rarity tiers (Common → Legendary)

### UI/UX
- 🌙 **Dark/Light Mode** — Premium dark theme by default with one-click toggle
- 📱 **Fully Responsive** — Mobile-first layout with collapsible sidebar
- 🎯 **Micro-interactions** — Hover effects, animations, streak pulses
- 🔔 **Toast Notifications** — Non-intrusive feedback for every action
- 💀 **Skeleton Loaders** — Professional loading states
- 📊 **Weekly SVG Chart** — Custom-built activity bar chart

---

## 🚀 Quick Start

### Prerequisites
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

### Run Locally
```bash
# Clone or extract the project
cd HabitForge

# Restore dependencies
dotnet restore

# Run the app
dotnet run
```

Then open: **http://localhost:5271**

### Publish
```bash
dotnet publish -c Release -o ./publish
```

---

## 📁 Project Structure

```
HabitForge/
├── Models/
│   ├── Habit.cs              # Habit entity + streak/completion logic
│   └── UserStats.cs          # User stats, level math, achievements, toasts
│
├── Services/
│   ├── LocalStorageService.cs   # Blazored.LocalStorage wrapper
│   ├── HabitService.cs          # Habit CRUD + completion logic
│   ├── GamificationService.cs   # Points, levels, achievement checks
│   └── ToastService.cs          # Toast + theme services
│
├── Pages/
│   ├── Dashboard.razor       # Main overview with stats + chart
│   ├── Habits.razor          # Habit list with filters
│   ├── Achievements.razor    # Achievement gallery by rarity
│   └── Calendar.razor        # Monthly completion heatmap
│
├── Components/
│   ├── HabitCard.razor         # Individual habit card with weekly dots
│   ├── AddHabitModal.razor     # Create/edit modal with icon/color pickers
│   ├── ProgressBar.razor       # Animated progress bar
│   ├── LevelBadge.razor        # Level tier badge (Common → Legendary)
│   ├── ToastContainer.razor    # Toast notification renderer
│   ├── WeeklyChart.razor       # SVG bar chart component
│   └── ConfirmDialog.razor     # Delete confirmation modal
│
├── Layout/
│   └── MainLayout.razor      # App shell: sidebar + topbar + content
│
└── wwwroot/
    ├── css/app.css           # Full 1200-line design system
    └── index.html            # Host page with Google Fonts
```

---

## 🎨 Design System

| Token | Value |
|-------|-------|
| Primary | `#6366F1` (Indigo) |
| Secondary | `#22C55E` (Green) |
| Accent | `#F59E0B` (Amber) |
| Background | `#0A0F1E` (Dark Navy) |
| Surface | `#1E293B` |
| Fonts | Syne (headings) + DM Sans (body) |

---

## 🏆 Achievement List

| Achievement | Trigger | Rarity |
|---|---|---|
| First Step | First completion | Common |
| On a Roll | 3-day streak | Common |
| Habit Collector | 5 habits created | Common |
| Week Warrior | 7-day streak | Rare |
| Fortnight Force | 14-day streak | Rare |
| Half Century | 50 total completions | Rare |
| Point Hoarder | 500 points | Rare |
| Rising Star | Level 5 | Rare |
| Centurion | 100 total completions | Epic |
| Millionaire Mind | 1000 points | Epic |
| Perfect Week | 7 days all habits done | Epic |
| Iron Will | 30-day streak | Legendary |
| Habit Master | Level 10 | Legendary |

---

## 🧩 Dependencies

- `Microsoft.AspNetCore.Components.WebAssembly` 8.0.0
- `Blazored.LocalStorage` 4.4.0

---

## 📄 License

MIT — build anything you like!
