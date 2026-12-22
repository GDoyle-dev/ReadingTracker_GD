using ReadingTracker_GD.Models;
using ReadingTracker_GD.ViewModels;
namespace ReadingTracker_GD.Views;

public partial class LibraryPage : ContentPage
{
    //store viewmodel that manages library display
    private LibraryViewModel _viewModel;
    //tracks settings version to check if preferences changed
    private int _settingsVersion = -1;
    public LibraryPage()
    {
        InitializeComponent();
        //create viewmodel and connect to page
        _viewModel = new LibraryViewModel();
        BindingContext = _viewModel;
    }

    //runs whenever library page becomes visible
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        //makes sure saved library has loaded before display books
        await App.Library.EnsureLoadedAsync();

        //check if app settings have changed since last applied
        if (_settingsVersion != App.SettingsVersion)
        {
            //apply user default sort & filter
            _viewModel.ApplyDefaults();
            //store current setting version
            _settingsVersion = App.SettingsVersion;
        }
        //refresh books using curent search, filter , sort options
        _viewModel.Refresh();
        //Reassigns ItemsSource to update dsiplayed book collection
        BooksView.ItemsSource = null;
        BooksView.ItemsSource = _viewModel.Books;
    }

    //run when user selects book from library
    private async void BooksView_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        //stop if no selected book
        if (e.CurrentSelection.Count == 0)
            return;

        //get selected book from collection
        LibraryBook? book = e.CurrentSelection[0] as LibraryBook;
        if (book != null)
        {
            //create nav parameters, pass selected book to BookEditPage
            Dictionary<string, object> parameters = new Dictionary<string, object>
            {
                {"Book", book }
            };
            //opens book editing page
            await Shell.Current.GoToAsync("bookedit", parameters);
        }
        //clear the selection so same book can be selected again later
        BooksView.SelectedItem = null;
    }

    private async void Settings_Clicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("settings");
    }
}