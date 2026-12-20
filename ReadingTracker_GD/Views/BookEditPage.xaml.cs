using System.Diagnostics;
using ReadingTracker_GD.Models;

namespace ReadingTracker_GD.Views;

[QueryProperty(nameof(Book), "Book")]

public partial class BookEditPage : ContentPage
{
    public LibraryBook? Book { get; set; }
    private LibraryBook _copy = new LibraryBook();
    private bool _loaded = false;

	public BookEditPage()
	{
        InitializeComponent();
        SizeChanged += OnPageSizeChanged;
	}

    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (_loaded || Book == null)
            return;

        _copy = Book.Clone();

        TitleLabel.Text = _copy.Title;
        AuthorLabel.Text = _copy.Authors;
        StatusPicker.SelectedItem = _copy.Status;
        CurrentPageEntry.Text = _copy.CurrentPage.ToString();
        TotalPageEntry.Text = _copy.TotalPage.ToString();
        RatingStepper.Value = _copy.Rating;
        ReviewEditor.Text = _copy.Review;
        ShowCover();

        _loaded = true;

    }

    private void ShowCover()
    {
        CoverImage.Source = _copy.DisplayCover;
    }

    private bool ReadNumber(string? text, out int value)
    {
        value = 0;
        if (string.IsNullOrWhiteSpace(text))
            return true;
        return int.TryParse(text, out value) && value >= 0;
    }

    

    private async void Save_Clicked(object? sender, EventArgs e)
    {
        if (Book == null)
            return;

        if(!ReadNumber(CurrentPageEntry.Text, out int current) || !ReadNumber(TotalPageEntry.Text, out int total))
        {
            await DisplayAlertAsync("Check your input", "Pages must be whole numbers, 0 or more", "OK");
            return;
        }

        if(total>0 && current > total)
        {
            await DisplayAlertAsync("Check your input", "The current page can't be greater than the total pages", "OK");
            return;
        }

        _copy.CurrentPage = current;
        _copy.TotalPage = total;
        _copy.Rating = (int)RatingStepper.Value;
        _copy.Review = (ReviewEditor.Text ?? "").Trim();
        _copy.SetStatus((StatusPicker.SelectedItem as string) ?? _copy.Status);

        Book.CopyFrom(_copy);
        await App.Library.SaveAsync();
        await Shell.Current.GoToAsync("..");
    }

    private async void Cancel_Clicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");

    }

    private async void Remove_Clicked(object? sender, EventArgs e)
    {
        if (Book == null)
            return;

        bool confirm = await DisplayAlertAsync("Remove Book", "Remove this Book from your Library?", "Remove", "Cancel");
        if (!confirm)
            return;

        await App.Library.RemoveAsync(Book);
        await Shell.Current.GoToAsync("..");

    }

    private async void ChooseCover_Clicked(object? sender, EventArgs e)
    {
        try
        {
            PickOptions options = new PickOptions
            {
                PickerTitle = "Choose a cover image",
                FileTypes = FilePickerFileType.Images
            };
            FileResult? result = await FilePicker.Default.PickAsync(options);
            if (result == null)
                return;

            string name = result.FileName.ToLower();
            if(!(name.EndsWith(".jpg") || name.EndsWith(".jpeg") || name.EndsWith(".png")))
            {
                await DisplayAlertAsync("Wrong file type", "Please choose a jpg or png image", "OK");
                return;
            }

            string fileKey = _copy.OpenLibraryKey.Replace("/", "_").ToLower();
            string fileName = "cover" + fileKey + "_" + DateTime.Now.Ticks + Path.GetExtension(name);
            string path = Path.Combine(FileSystem.Current.AppDataDirectory, fileName);

            using Stream input = await result.OpenReadAsync();
            using FileStream output = File.Create(path);
            await input.CopyToAsync(output);

            _copy.CustomImageFile = fileName;
            ShowCover();
        }
        catch (Exception ex)
        {
            Debug.WriteLine(ex.Message);
            await DisplayAlertAsync("Error", "Couldn't load that image.", "OK");
        }
    }

    private void RemoveCover_Clicked(object? sender, EventArgs e)
    {
        _copy.CustomImageFile = "";
        ShowCover(); 
    }

    private void OnPageSizeChanged(object? sender, EventArgs e)
    {
        if (Width <= 0)
            return;
        EditGrid.ColumnDefinitions.Clear();

        if (Width > 700)
        {
            EditGrid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
            EditGrid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
            Grid.SetRow(FormPanel, 0);
            Grid.SetColumn(FormPanel, 1);
        }
        else
        {
            EditGrid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
            Grid.SetRow(FormPanel, 1);
            Grid.SetColumn(FormPanel, 0);
        }
    }
}