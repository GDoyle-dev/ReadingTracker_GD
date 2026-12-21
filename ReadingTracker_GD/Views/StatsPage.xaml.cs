using ReadingTracker_GD.Models;
namespace ReadingTracker_GD.Views;

public partial class StatsPage : ContentPage
{
    private readonly string[] _months = { "Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec" };

    public StatsPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await App.Library.EnsureLoadedAsync();
       await ShowGoal();
        ShowStats();

        if (App.Settings.AnimationsEnabled)
        {
            GoalHeading.Opacity = 0;
            GoalHeading.Scale = 0.8;
            await Task.WhenAll(GoalHeading.FadeToAsync(1, 500), GoalHeading.ScaleToAsync(1, 500, Easing.SpringOut));
        }
    }

    private bool CompletedThisYear(LibraryBook book, int year)
    {
        return book.Status == "Completed" && book.DateFinish != null && book.DateFinish.Value.Year == year;
    }

    private async Task ShowGoal()
    {
        int year = DateTime.Now.Year;
        int target = Preferences.Default.Get("GoalTarget" + year, 0);

        int done = 0;
        foreach (LibraryBook book in App.Library.Books)
        {
            if (CompletedThisYear(book, year))
                done++;
        }

        GoalHeading.Text = $"{year} Reading Challenge";

        if (target <= 0)
        {
            GoalLabel.Text = $"No goal set yet. {done} completed so far this year.";
            GoalBar.Progress = 0;
            PaceLabel.Text = "";
            return;
        }
        GoalLabel.Text = $"{done} of {target} books";
        double fraction = Math.Min(1.0, (double)done / target);
        if (App.Settings.AnimationsEnabled)
            await GoalBar.ProgressTo(fraction, 600, Easing.CubicOut);
        else
            GoalBar.Progress = fraction;

        int daysInYear = DateTime.IsLeapYear(year) ? 366 : 365;
        double expected = target * DateTime.Now.DayOfYear / (double)daysInYear;
        double difference = done - expected;
        if (done >= target)
            PaceLabel.Text = "Goal reached";
        else if (difference >= 0)
            PaceLabel.Text = $"You are {Math.Ceiling(difference)} books ahead of your pace.";
        else
            PaceLabel.Text = $"You are {Math.Ceiling(-difference)} books behind your pace.";

    }

    private async void SetGoal_Clicked(object? sender, EventArgs e)
    {
        if (!int.TryParse(GoalEntry.Text, out int target) || target < 1 || target > 1000)
        {
            GoalLabel.Text = "Enter a whole number 1 to 1000";
            return;
        }
        Preferences.Default.Set("GoalTarget" + DateTime.Now.Year, target);
        GoalEntry.Text = "";
       await ShowGoal();
    }

    private void ShowStats()
    {
        int year = DateTime.Now.Year;
        int[] perMonth = new int[12];
        int ratingTotal = 0;
        int ratingCount = 0;
        int pagesRead = 0;
        Dictionary<string, int> authorCounts = new Dictionary<string, int>();

        foreach (LibraryBook book in App.Library.Books)
        {
            if (book.Status != "Completed")
                continue;

            if (book.DateFinish != null && book.DateFinish.Value.Year == year)
                perMonth[book.DateFinish.Value.Month - 1]++;

            if (book.Rating > 0)
            {
                ratingTotal += book.Rating;
                ratingCount++;
            }

            pagesRead += book.TotalPage;

            foreach (string part in book.Authors.Split(','))
            {
                string name = part.Trim();
                if (name == "" || name == "Unknown author")
                    continue;
                if (authorCounts.ContainsKey(name))
                    authorCounts[name]++;
                else
                    authorCounts[name] = 1;
            }
        }

        if (ratingCount > 0)
            AverageLabel.Text = $"Average rating: {(double)ratingTotal / ratingCount:F1}/5";
        else
            AverageLabel.Text = "Average rating: No rating yet";


        PagesLabel.Text = $"Total pages in completed books: {pagesRead}";

        MonthlyLayout.Children.Clear();
        int most = 0;
        foreach (int count in perMonth)
        {
            if (count > most)
                most = count;
        }

        for (int i = 0; i < 12; i++)
        {
            Grid row = new Grid { ColumnSpacing = 8 };
            row.ColumnDefinitions.Add(new ColumnDefinition(new GridLength(40)));
            row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
            row.ColumnDefinitions.Add(new ColumnDefinition(new GridLength(30)));

            row.Add(new Label { Text = _months[i], VerticalOptions = LayoutOptions.Center }, 0, 0);
            row.Add(new ProgressBar { Progress = most > 0 ? (double)perMonth[i] / most : 0 }, 1, 0);
            row.Add(new Label { Text = perMonth[i].ToString(), VerticalOptions = LayoutOptions.Center }, 2, 0);

            MonthlyLayout.Add(row);

        }

        AuthorsLayout.Children.Clear();
        if ((authorCounts.Count == 0))
        {
            AuthorsLayout.Add(new Label { Text = "Complete some books to see your top authors" });
            return;
        }

        int shown = 0;
        foreach (var pair in authorCounts.OrderByDescending(p => p.Value))
        {
            AuthorsLayout.Add(new Label { Text = $"{pair.Key}: {pair.Value} book(s)" });
            shown++;
            if (shown == 5)
                break;
        }
    }

    private async void Settings_Clicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("settings");
    }
}