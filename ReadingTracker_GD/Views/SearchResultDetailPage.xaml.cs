using ReadingTracker_GD.Models;

namespace ReadingTracker_GD.Views;

[QueryProperty(nameof(Doc), "Doc")]

public partial class SearchResultDetailPage : ContentPage
{
    public SearchDoc? Doc { get; set; }
    private bool _loaded = false;

    public SearchResultDetailPage()
    {
        InitializeComponent();
        StatusPicker.SelectedIndex = 0;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (_loaded)
            return;
        BindingContext = Doc;
        _loaded = true;
    }

    private async void Add_Clicked(object? sender, EventArgs e)
    {
        if (Doc == null || string.IsNullOrWhiteSpace(Doc.Key))
        {
            await DisplayAlertAsync("Error", "This book cannot be added", "OK");
            return;
        }
        try
        {
            await App.Library.EnsureLoadedAsync();
            if (App.Library.Find(Doc.Key) != null)
            {
                StatusLabel.Text = "Already in library";
                return;
            }

            LibraryBook book = new LibraryBook
            {
                OpenLibraryKey = Doc.Key,
                Title = Doc.DisplayTitle,
                Authors = Doc.DisplayAuthors,
                FirstPublishYear = Doc.FirstPublishYear ?? 0,
                CoverId = Doc.CoverId ?? 0
            };
            book.SetStatus((StatusPicker.SelectedItem as string) ?? "Want to Read");

            await App.Library.AddAsync(book);

            if (App.Settings.AnimationsEnabled)
            {
                await AddButton.ScaleToAsync(1.15, 120);
                await AddButton.ScaleToAsync(1, 120);
            }
            StatusLabel.Text = "Added to library";

        }
        catch (Exception)
        {
            await DisplayAlertAsync("Error", "Failed to add book to library", "OK");
        }

    }
}
