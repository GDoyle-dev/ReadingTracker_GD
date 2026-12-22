using ReadingTracker_GD.Models;
namespace ReadingTracker_GD.Views;

public partial class StatsPage : ContentPage
{
    //store months used when displaying statistics
    private readonly string[] _months = { "Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec" };

    public StatsPage()
    {
        InitializeComponent();
    }

    //runs whenever stats page appear
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        //ensures library data has been loaded
        await App.Library.EnsureLoadedAsync();
        //updates reading goals and stats
       await ShowGoal();
        ShowStats();

        //plays animation if enabled
        if (App.Settings.AnimationsEnabled)
        {
            GoalHeading.Opacity = 0;
            GoalHeading.Scale = 0.8;
            //fades in and enlarges heading at same time
            await Task.WhenAll(GoalHeading.FadeToAsync(1, 500), GoalHeading.ScaleToAsync(1, 500, Easing.SpringOut));
        }
    }

    //checks if book was completed during the specified year
    private bool CompletedThisYear(LibraryBook book, int year)
    {
        return book.Status == "Completed" && book.DateFinish != null && book.DateFinish.Value.Year == year;
    }

    // Displays the reading challenge & updates progress
    private async Task ShowGoal()
    {
        //gets current year and reading goal saved for that year
        int year = DateTime.Now.Year;
        int target = Preferences.Default.Get("GoalTarget" + year, 0);

        //counts books completed this year
        int done = 0;
        foreach (LibraryBook book in App.Library.Books)
        {
            if (CompletedThisYear(book, year))
                done++;
        }
        //updates reading challenge heading
        GoalHeading.Text = $"{year} Reading Challenge";

        //displays message if no goal set
        if (target <= 0)
        {
            GoalLabel.Text = $"No goal set yet. {done} completed so far this year.";
            GoalBar.Progress = 0;
            PaceLabel.Text = "";
            return;
        }
        //display num books completed compared to target
        GoalLabel.Text = $"{done} of {target} books";
        // Calculates fraction of reading goal completed
        double fraction = Math.Min(1.0, (double)done / target);
        //Animates the progress bar if enabled
        if (App.Settings.AnimationsEnabled)
            await GoalBar.ProgressTo(fraction, 600, Easing.CubicOut);
        else
            GoalBar.Progress = fraction;
        //Calculates how many days are in the current year
        int daysInYear = DateTime.IsLeapYear(year) ? 366 : 365;
        //Calculates how many books should have been completed by today's date
        double expected = target * DateTime.Now.DayOfYear / (double)daysInYear;
        //Comparesactual num of completed books with expected num
        double difference = done - expected;
        //displays if reading goal reached or current progress
        if (done >= target)
            PaceLabel.Text = "Goal reached";
        else if (difference >= 0)
            PaceLabel.Text = $"You are {Math.Ceiling(difference)} books ahead of your pace.";
        else
            PaceLabel.Text = $"You are {Math.Ceiling(-difference)} books behind your pace.";

    }

    //handles setting new goal
    private async void SetGoal_Clicked(object? sender, EventArgs e)
    {
        //checks if goal is valid num between 1 & 1000
        if (!int.TryParse(GoalEntry.Text, out int target) || target < 1 || target > 1000)
        {
            GoalLabel.Text = "Enter a whole number 1 to 1000";
            return;
        }
        //saves reading goal using current year as part of preference key
        Preferences.Default.Set("GoalTarget" + DateTime.Now.Year, target);
        //clear field after save
        GoalEntry.Text = "";
        //refresh goal display
       await ShowGoal();
    }

    //calc & display user stats
    private void ShowStats()
    {
        //gets current year and creates variables for stats
        int year = DateTime.Now.Year;
        int[] perMonth = new int[12];
        int ratingTotal = 0;
        int ratingCount = 0;
        int pagesRead = 0;
        //Stores each author's name and the number of completed books by that author
        Dictionary<string, int> authorCounts = new Dictionary<string, int>();
        // Goes through every book in the library
        foreach (LibraryBook book in App.Library.Books)
        {
            //only include books completed
            if (book.Status != "Completed")
                continue;
            //counts completed books in correct month of current year
            if (book.DateFinish != null && book.DateFinish.Value.Year == year)
                perMonth[book.DateFinish.Value.Month - 1]++;
            //adds book rating to total if rated
            if (book.Rating > 0)
            {
                ratingTotal += book.Rating;
                ratingCount++;
            }
            //adds book total pages to pages read
            pagesRead += book.TotalPage;
            //splits authors if book has multiple
            foreach (string part in book.Authors.Split(','))
            {
                //removes extra spaces from name
                string name = part.Trim();
                //skips empty names and books with unknown
                if (name == "" || name == "Unknown author")
                    continue;
                //increases author book count if already exist in dictionary
                if (authorCounts.ContainsKey(name))
                    authorCounts[name]++;
                //add author to dictionary if not listed already
                else
                    authorCounts[name] = 1;
            }
        }
        //calcs & display average raring if books rated
        if (ratingCount > 0)
            AverageLabel.Text = $"Average rating: {(double)ratingTotal / ratingCount:F1}/5";
        else
            AverageLabel.Text = "Average rating: No rating yet";

        //displays total num of pages in completed books
        PagesLabel.Text = $"Total pages in completed books: {pagesRead}";

        //clear previous monthly stats before displaying updated results
        MonthlyLayout.Children.Clear();
        //finds highest num books completed in one month
        int most = 0;
        foreach (int count in perMonth)
        {
            if (count > most)
                most = count;
        }
        //create row for each month contains name progressBar book count
        for (int i = 0; i < 12; i++)
        {
            Grid row = new Grid { ColumnSpacing = 8 };
            //create 3 cols for month name progressBar book count
            row.ColumnDefinitions.Add(new ColumnDefinition(new GridLength(40)));
            row.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
            row.ColumnDefinitions.Add(new ColumnDefinition(new GridLength(30)));

            //add month to first col
            row.Add(new Label { Text = _months[i], VerticalOptions = LayoutOptions.Center }, 0, 0);
            //add ProgressBar shows num books completed in month
            row.Add(new ProgressBar { Progress = most > 0 ? (double)perMonth[i] / most : 0 }, 1, 0);
            //add num books completed
            row.Add(new Label { Text = perMonth[i].ToString(), VerticalOptions = LayoutOptions.Center }, 2, 0);

            //add completed monthly row to page
            MonthlyLayout.Add(row);

        }
        //clear previous author stats
        AuthorsLayout.Children.Clear();
        //display message if no author to show
        if ((authorCounts.Count == 0))
        {
            AuthorsLayout.Add(new Label { Text = "Complete some books to see your top authors" });
            return;
        }
        //display 5 authors with highest num of completed books
        int shown = 0;
        foreach (var pair in authorCounts.OrderByDescending(p => p.Value))
        {
            AuthorsLayout.Add(new Label { Text = $"{pair.Key}: {pair.Value} book(s)" });
            shown++;
            //stops displaying after first 5
            if (shown == 5)
                break;
        }
    }

    //opens settings page when settings clicked
    private async void Settings_Clicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("settings");
    }
}