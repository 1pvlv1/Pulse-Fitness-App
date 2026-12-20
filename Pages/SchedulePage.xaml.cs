
using Microsoft.Maui.Controls.Shapes;
using System.Globalization;
using System.Text.Json;

namespace Pulse.Pages
{
    public partial class SchedulePage : ContentPage
    {
        private DateTime _selectedDate = new DateTime(2026, 12, 21);

        private const string StorageKey = "PulseScheduleState";

        private readonly Dictionary<int, List<Workout>> _workouts = new()
        {
            // Понедельник, 21 декабря
            [21] = new()
            {
                new("09:00 — 10:00", "Functional Training",
                    "Функциональная тренировка", "Александр", 6),
                new("11:30 — 12:30", "Mind & Body",
                    "Йога и растяжка", "Мария", 4),
                new("18:00 — 19:00", "Power Training",
                    "Силовая тренировка", "Дмитрий", 8),
                new("19:30 — 20:30", "Boxing",
                    "Бокс", "Андрей", 0)
            },

            // Вторник, 22 декабря
            [22] = new()
            {
                new("10:00 — 11:00", "Stretching",
                    "Растяжка", "Мария", 5),
                new("18:00 — 19:00", "Power Training",
                    "Силовая тренировка", "Дмитрий", 7)
            },

            // Среда, 23 декабря
            [23] = new()
            {
                new("09:00 — 10:00", "Functional Training",
                    "Функциональная тренировка", "Александр", 6),
                new("17:30 — 18:30", "Pilates",
                    "Пилатес", "Елена", 3),
                new("19:00 — 20:00", "Boxing",
                    "Бокс", "Андрей", 5)
            },

            // Четверг, 24 декабря
            [24] = new()
            {
                new("11:00 — 12:00", "Mind & Body",
                    "Йога и растяжка", "Мария", 4),
                new("18:00 — 19:00", "Power Training",
                    "Силовая тренировка", "Дмитрий", 8)
            },

            // Пятница, 25 декабря
            [25] = new()
            {
                new("09:30 — 10:30", "Functional Training",
                    "Функциональная тренировка", "Александр", 6),
                new("17:00 — 18:00", "Pilates",
                    "Пилатес", "Елена", 3)
            },

            // Суббота, 26 декабря
            [26] = new()
            {
                new("10:00 — 11:00", "Stretching",
                    "Растяжка", "Мария", 5),
                new("18:30 — 19:30", "Boxing",
                    "Бокс", "Андрей", 5)
            },

            // Воскресенье, 27 декабря
            [27] = new()
            {
                new("09:00 — 10:00", "Power Training",
                    "Силовая тренировка", "Дмитрий", 8),
                new("12:00 — 13:00", "Mind & Body",
                    "Йога и растяжка", "Мария", 4),
                new("17:00 — 18:00", "Functional Training",
                    "Функциональная тренировка", "Александр", 6)
            }
        };

        public SchedulePage()
        {
            InitializeComponent();

            LoadSavedState();

            BuildDateSelector();
            ShowWorkouts(_selectedDate);
        }

        // Загрузка сохранённых записей
        private void LoadSavedState()
        {
            try
            {
                string json = Preferences.Get(StorageKey, "");

                if (string.IsNullOrWhiteSpace(json))
                    return;

                var savedStates =
                    JsonSerializer.Deserialize<Dictionary<string, WorkoutState>>(json);

                if (savedStates == null)
                    return;

                foreach (var day in _workouts)
                {
                    foreach (var workout in day.Value)
                    {
                        string key = GetWorkoutKey(day.Key, workout);

                        if (savedStates.TryGetValue(key, out var state))
                        {
                            workout.IsBooked = state.IsBooked;
                            workout.AvailablePlaces = state.AvailablePlaces;
                        }
                    }
                }
            }
            catch
            {
                // Если сохранённые данные повреждены,
                // приложение продолжит работу с исходными данными.
            }
        }

        // Сохранение записей
        private void SaveState()
        {
            var savedStates = new Dictionary<string, WorkoutState>();

            foreach (var day in _workouts)
            {
                foreach (var workout in day.Value)
                {
                    string key = GetWorkoutKey(day.Key, workout);

                    savedStates[key] = new WorkoutState
                    {
                        IsBooked = workout.IsBooked,
                        AvailablePlaces = workout.AvailablePlaces
                    };
                }
            }

            string json = JsonSerializer.Serialize(savedStates);

            Preferences.Set(StorageKey, json);
        }

        private string GetWorkoutKey(int day, Workout workout)
        {
            return $"202612{day:D2}_{workout.Time}_{workout.Name}";
        }

        private void BuildDateSelector()
        {
            DatesGrid.Children.Clear();

            var culture = new CultureInfo("ru-RU");

            for (int day = 21; day <= 27; day++)
            {
                DateTime date = new DateTime(2026, 12, day);
                bool isSelected = date.Date == _selectedDate.Date;

                var dayLabel = new Label
                {
                    Text = date.ToString("ddd", culture).ToUpper(culture),
                    FontSize = 10,
                    TextColor = isSelected
                        ? Color.FromArgb("#B8AA96")
                        : Color.FromArgb("#8C8982"),
                    HorizontalTextAlignment = TextAlignment.Center
                };

                var numberLabel = new Label
                {
                    Text = day.ToString(),
                    FontSize = 17,
                    FontAttributes = FontAttributes.Bold,
                    TextColor = isSelected
                        ? Color.FromArgb("#F5F2EC")
                        : Color.FromArgb("#252522"),
                    HorizontalTextAlignment = TextAlignment.Center
                };

                var content = new VerticalStackLayout
                {
                    Spacing = 5,
                    HorizontalOptions = LayoutOptions.Fill,
                    Children = { dayLabel, numberLabel }
                };

                var border = new Border
                {
                    BackgroundColor = isSelected
                        ? Color.FromArgb("#252522")
                        : Colors.Transparent,
                    StrokeThickness = 0,
                    Padding = new Thickness(4, 10),
                    StrokeShape = new RoundRectangle
                    {
                        CornerRadius = 12
                    },
                    Content = content
                };

                var tap = new TapGestureRecognizer
                {
                    CommandParameter = date
                };

                tap.Tapped += OnDateTapped;
                border.GestureRecognizers.Add(tap);

                DatesGrid.Add(border);
                Grid.SetColumn(border, day - 21);
            }
        }

        private void OnDateTapped(object? sender, TappedEventArgs e)
        {
            if (e.Parameter is DateTime date)
            {
                _selectedDate = date;

                BuildDateSelector();
                ShowWorkouts(_selectedDate);
            }
        }

        private void ShowWorkouts(DateTime date)
        {
            var culture = new CultureInfo("ru-RU");

            SelectedDateLabel.Text =
                culture.TextInfo.ToTitleCase(
                    date.ToString("dddd, d MMMM", culture));

            WorkoutsLayout.Children.Clear();

            if (!_workouts.TryGetValue(date.Day, out var workouts))
            {
                WorkoutCountLabel.Text = "0 занятий";

                WorkoutsLayout.Children.Add(new Label
                {
                    Text = "На этот день тренировок пока нет.",
                    FontSize = 14,
                    TextColor = Color.FromArgb("#8C8982"),
                    Margin = new Thickness(0, 10)
                });

                return;
            }

            WorkoutCountLabel.Text =
                $"{workouts.Count} {GetWorkoutWord(workouts.Count)}";

            foreach (var workout in workouts)
            {
                WorkoutsLayout.Children.Add(CreateWorkoutCard(workout));
            }
        }

        private Border CreateWorkoutCard(Workout workout)
        {
            var timeGrid = new Grid
            {
                ColumnDefinitions =
                {
                    new ColumnDefinition(GridLength.Star),
                    new ColumnDefinition(GridLength.Auto)
                }
            };

            timeGrid.Add(new Label
            {
                Text = workout.Time,
                FontSize = 14,
                FontAttributes = FontAttributes.Bold
            });

            var placesLabel = new Label
            {
                Text = workout.AvailablePlaces == 0
                    ? "Мест нет"
                    : $"{workout.AvailablePlaces} мест",
                FontSize = 12,
                TextColor = Color.FromArgb("#8C8982")
            };

            timeGrid.Add(placesLabel);
            Grid.SetColumn(placesLabel, 1);

            var titleLayout = new VerticalStackLayout
            {
                Spacing = 4,
                Children =
                {
                    new Label
                    {
                        Text = workout.Name,
                        FontSize = 20,
                        FontAttributes = FontAttributes.Bold
                    },
                    new Label
                    {
                        Text = workout.Description,
                        FontSize = 13,
                        TextColor = Color.FromArgb("#8C8982")
                    }
                }
            };

            var trainerGrid = new Grid
            {
                ColumnDefinitions =
                {
                    new ColumnDefinition(GridLength.Star),
                    new ColumnDefinition(GridLength.Auto)
                }
            };

            var trainerLayout = new VerticalStackLayout
            {
                Spacing = 3,
                Children =
                {
                    new Label
                    {
                        Text = "ТРЕНЕР",
                        FontSize = 10,
                        TextColor = Color.FromArgb("#8C8982")
                    },
                    new Label
                    {
                        Text = workout.Trainer,
                        FontSize = 14,
                        FontAttributes = FontAttributes.Bold
                    }
                }
            };

            trainerGrid.Add(trainerLayout);

            var durationLabel = new Label
            {
                Text = "60 мин",
                FontSize = 12,
                TextColor = Color.FromArgb("#8C8982"),
                VerticalOptions = LayoutOptions.Center
            };

            trainerGrid.Add(durationLabel);
            Grid.SetColumn(durationLabel, 1);

            var bookingButton = new Button
            {
                Text = workout.IsBooked
                    ? "Вы записаны"
                    : workout.AvailablePlaces <= 0
                        ? "Мест нет"
                        : "Записаться",

                BackgroundColor = workout.IsBooked || workout.AvailablePlaces <= 0
                    ? Color.FromArgb("#8C8982")
                    : Color.FromArgb("#252522"),

                TextColor = Color.FromArgb("#F5F2EC"),
                CornerRadius = 12,
                HeightRequest = 46,

                IsEnabled = workout.IsBooked || workout.AvailablePlaces > 0
            };

            bookingButton.Clicked += async (sender, args) =>
            {
                if (workout.IsBooked)
                {
                    bool cancel = await DisplayAlert(
                        "Отмена записи",
                        $"Вы действительно хотите отменить запись на «{workout.Name}»?",
                        "Отменить запись",
                        "Назад");

                    if (cancel)
                    {
                        workout.IsBooked = false;
                        workout.AvailablePlaces++;

                        SaveState();
                        ShowWorkouts(_selectedDate);

                        await DisplayAlert(
                            "Запись отменена",
                            "Вы успешно отменили запись. Место снова доступно.",
                            "Понятно");
                    }
                }
                else
                {
                    if (workout.AvailablePlaces <= 0)
                        return;

                    bool answer = await DisplayAlert(
                        "Запись на тренировку",
                        $"Хотите записаться на занятие «{workout.Name}»?",
                        "Записаться",
                        "Отмена");

                    if (answer)
                    {
                        workout.IsBooked = true;
                        workout.AvailablePlaces--;

                        SaveState();
                        ShowWorkouts(_selectedDate);

                        await DisplayAlert(
                            "Отлично!",
                            "Вы успешно записаны на тренировку!",
                            "Понятно");
                    }
                }
            };

            var layout = new VerticalStackLayout
            {
                Spacing = 13,
                Children =
                {
                    timeGrid,
                    titleLayout,
                    new BoxView
                    {
                        HeightRequest = 1,
                        Color = Color.FromArgb("#D8D0C3")
                    },
                    trainerGrid,
                    bookingButton
                }
            };

            return new Border
            {
                BackgroundColor = Color.FromArgb("#EAE6DF"),
                StrokeThickness = 0,
                Padding = 18,
                StrokeShape = new RoundRectangle
                {
                    CornerRadius = 18
                },
                Content = layout
            };
        }

        private string GetWorkoutWord(int count)
        {
            if (count % 10 == 1 && count % 100 != 11)
                return "занятие";

            if (count % 10 >= 2 && count % 10 <= 4
                && (count % 100 < 12 || count % 100 > 14))
                return "занятия";

            return "занятий";
        }

        private class WorkoutState
        {
            public bool IsBooked { get; set; }
            public int AvailablePlaces { get; set; }
        }

        private class Workout
        {
            public string Time { get; }
            public string Name { get; }
            public string Description { get; }
            public string Trainer { get; }
            public int AvailablePlaces { get; set; }
            public bool IsBooked { get; set; }

            public Workout(
                string time,
                string name,
                string description,
                string trainer,
                int availablePlaces)
            {
                Time = time;
                Name = name;
                Description = description;
                Trainer = trainer;
                AvailablePlaces = availablePlaces;
                IsBooked = false;
            }
        }
    }
}
