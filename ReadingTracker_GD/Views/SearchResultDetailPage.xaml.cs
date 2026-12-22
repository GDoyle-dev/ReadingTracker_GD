using ReadingTracker_GD.Models;

namespace ReadingTracker_GD.Views;

//lets page to receive searchDoc object through shell nav
[QueryProperty(nameof(Doc), "Doc")]

public partial class SearchResultDetailPage : ContentPage
{
    //store book received from search results page
    public SearchDoc? Doc { get; set; }
    //tracks if page has already been loaded
    private bool _loaded = false;

    public SearchResultDetailPage()
    {
        InitializeComponent();
        //sets default reading status to first option
        StatusPicker.SelectedIndex = 0;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        //stops page from setting up data more than once
        if (_loaded)
            return;
        //connects selected book to pages data bindings
        BindingContext = Doc;
        _loaded = true;
    }

    //adding selected book to user library
    private async void Add_Clicked(object? sender, EventArgs e)
    {
        //checks if valid book & Open Library key are available
        if (Doc == null || string.IsNullOrWhiteSpace(Doc.Key))
        {
            await DisplayAlertAsync("Error", "This book cannot be added", "OK");
            return;
        }
        try
        {
            //Makes sure the library data has loaded
            await App.Library.EnsureLoadedAsync();
            //checks if book already exists in the library
            if (App.Library.Find(Doc.Key) != null)
            {
                StatusLabel.Text = "Already in library";
                return;
            }
            //creates new libraryBook using selected details
            LibraryBook book = new LibraryBook
            {
                OpenLibraryKey = Doc.Key,
                Title = Doc.DisplayTitle,
                Authors = Doc.DisplayAuthors,
                FirstPublishYear = Doc.FirstPublishYear ?? 0,
                CoverId = Doc.CoverId ?? 0,
                TotalPage = Doc.NumberofPagesMedian ?? 0
            };
            //sets book status based on selected option
            book.SetStatus((StatusPicker.SelectedItem as string) ?? "Want to Read");

            //Adds the new book to the library
            await App.Library.AddAsync(book);

            if (App.Settings.AnimationsEnabled)
            {
                await AddButton.ScaleToAsync(1.15, 120);
                await AddButton.ScaleToAsync(1, 120);
            }
            //displays confirmation messeage
            StatusLabel.Text = "Added to library";

        }
        catch (Exception)
        {
            //displays if error adding book
            await DisplayAlertAsync("Error", "Failed to add book to library", "OK");
        }

    }
}
