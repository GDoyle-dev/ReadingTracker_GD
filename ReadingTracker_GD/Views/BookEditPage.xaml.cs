using System.Diagnostics;
using ReadingTracker_GD.Models;

namespace ReadingTracker_GD.Views;

//recieve selected books when navigating page
[QueryProperty(nameof(Book), "Book")]

public partial class BookEditPage : ContentPage
{
    //store the book selected from library
    public LibraryBook? Book { get; set; }
    //holds copy of book while user makes changes
    private LibraryBook _copy = new LibraryBook();
   //tracks if book details have already loaded
    private bool _loaded = false;

	public BookEditPage()
	{
        InitializeComponent();
        //calls layout method when page size changes
        SizeChanged += OnPageSizeChanged;
	}

    //runs when page is visible
    protected override void OnAppearing()
    {
        base.OnAppearing();
        //stops details loading again or if no book received
        if (_loaded || Book == null)
            return;
        //create copy so changes not applied until user save
        _copy = Book.Clone();

        //display book details iin page controls
        TitleLabel.Text = _copy.Title;
        AuthorLabel.Text = _copy.Authors;
        StatusPicker.SelectedItem = _copy.Status;
        CurrentPageEntry.Text = _copy.CurrentPage.ToString();
        TotalPageEntry.Text = _copy.TotalPage.ToString();
        RatingStepper.Value = _copy.Rating;
        ReviewEditor.Text = _copy.Review;
        ShowCover();

        //mark book details loaded
        _loaded = true;

    }

    //display cover image stored in book copy
    private void ShowCover()
    {
        CoverImage.Source = _copy.DisplayCover;
    }

    //check if entered value is valid
    private bool ReadNumber(string? text, out int value)
    {
        value = 0;
        //allow field to be empty
        if (string.IsNullOrWhiteSpace(text))
            return true;
        //convert text into integer and check not -ve
        return int.TryParse(text, out value) && value >= 0;
    }

    
    //save changes made to book
    private async void Save_Clicked(object? sender, EventArgs e)
    {
        //stop save operation if no book received
        if (Book == null)
            return;

        //check both page num field valid
        if(!ReadNumber(CurrentPageEntry.Text, out int current) || !ReadNumber(TotalPageEntry.Text, out int total))
        {
            await DisplayAlertAsync("Check your input", "Pages must be whole numbers, 0 or more", "OK");
            return;
        }
        //check that current page not greater than total pages
        if(total>0 && current > total)
        {
            await DisplayAlertAsync("Check your input", "The current page can't be greater than the total pages", "OK");
            return;
        }

        //update copy with user values
        _copy.CurrentPage = current;
        _copy.TotalPage = total;
        _copy.Rating = (int)RatingStepper.Value;
        _copy.Review = (ReviewEditor.Text ?? "").Trim();
        //update book status using selected option
        _copy.SetStatus((StatusPicker.SelectedItem as string) ?? _copy.Status);

        //copies updated details into original book
        Book.CopyFrom(_copy);
        //saves update library return to previous page
        await App.Library.SaveAsync();
        await Shell.Current.GoToAsync("..");
    }

    //cancel editing return to previous page with no save
    private async void Cancel_Clicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");

    }

    //remove seleected book from library
    private async void Remove_Clicked(object? sender, EventArgs e)
    {
        if (Book == null)
            return;

        //ask user to confirm before removing
        bool confirm = await DisplayAlertAsync("Remove Book", "Remove this Book from your Library?", "Remove", "Cancel");
        if (!confirm)
            return;

        //remove book saves updated library return to previous page
        await App.Library.RemoveAsync(Book);
        await Shell.Current.GoToAsync("..");

    }

    //allows user to choose custom cover image from device
    private async void ChooseCover_Clicked(object? sender, EventArgs e)
    {
        try
        {
            //set up file piicker to display image files
            PickOptions options = new PickOptions
            {
                PickerTitle = "Choose a cover image",
                FileTypes = FilePickerFileType.Images
            };
            //open filepicker gets selected image
            FileResult? result = await FilePicker.Default.PickAsync(options);
            if (result == null)
                return;

            //check selected file for supported image extension
            string name = result.FileName.ToLower();
            if(!(name.EndsWith(".jpg") || name.EndsWith(".jpeg") || name.EndsWith(".png")))
            {
                await DisplayAlertAsync("Wrong file type", "Please choose a jpg or png image", "OK");
                return;
            }

            //create filename using book key and current time
            string fileKey = _copy.OpenLibraryKey.Replace("/", "_").ToLower();
            string fileName = "cover" + fileKey + "_" + DateTime.Now.Ticks + Path.GetExtension(name);
            //get location where custom image will be stored
            string path = Path.Combine(FileSystem.Current.AppDataDirectory, fileName);

            //copy selected image to apps storage folder
            using Stream input = await result.OpenReadAsync();
            using (FileStream output = File.Create(path))
            {
                await input.CopyToAsync(output);
            }
                
            //file streams are closed so image can be loaded
            //update book copy to use new image
            _copy.CustomImageFile = fileName;
            ShowCover();
        }
        catch (Exception ex)
        {
            //write error message to debug and displays
            Debug.WriteLine(ex.ToString());
            await DisplayAlertAsync("Error", ex.Message, "OK");
        }
    }

    //remove custom cover image & display default
    private void RemoveCover_Clicked(object? sender, EventArgs e)
    {
        _copy.CustomImageFile = "";
        ShowCover(); 
    }

    //adjust page layout depending on screen width
    private void OnPageSizeChanged(object? sender, EventArgs e)
    {
        //stops if page doesn't have valid width
        if (Width <= 0)
            return;
        //clear existing columns before new layout
        EditGrid.ColumnDefinitions.Clear();
        //2 columns used on wide screens
        if (Width > 700)
        {
            EditGrid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
            EditGrid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
            //place form in second col
            Grid.SetRow(FormPanel, 0);
            Grid.SetColumn(FormPanel, 1);
        }
        else
        {
            //one col on smaller screen
            EditGrid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
            //place form beneath cover section
            Grid.SetRow(FormPanel, 1);
            Grid.SetColumn(FormPanel, 0);
        }
    }
}