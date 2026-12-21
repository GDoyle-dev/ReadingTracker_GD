using ReadingTracker_GD.Models;
using ReadingTracker_GD.ViewModels;
namespace ReadingTracker_GD.Views;

public partial class LibraryPage : ContentPage
{

    private LibraryViewModel _viewModel;
    private int _settingsVersion = -1;
    public LibraryPage()
    {
        InitializeComponent();
        _viewModel = new LibraryViewModel();
        BindingContext = _viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await App.Library.EnsureLoadedAsync();

        if (_settingsVersion != App.SettingsVersion)
        {
            _viewModel.ApplyDefaults();
            _settingsVersion = App.SettingsVersion;
        }
        _viewModel.Refresh();
        BooksView.ItemsSource = null;
        BooksView.ItemsSource = _viewModel.Books;
    }

    private async void BooksView_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.Count == 0)
            return;

        LibraryBook? book = e.CurrentSelection[0] as LibraryBook;
        if (book != null)
        {
            Dictionary<string, object> parameters = new Dictionary<string, object>
            {
                {"Book", book }
            };
            await Shell.Current.GoToAsync("bookedit", parameters);
        }
        BooksView.SelectedItem = null;
    }

    private async void Settings_Clicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("settings");
    }
}