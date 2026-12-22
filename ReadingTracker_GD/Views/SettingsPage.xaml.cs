using ReadingTracker_GD.Models;

namespace ReadingTracker_GD.Views;

public partial class SettingsPage : ContentPage
{
	//create copy of current settings so changes can be made before saving
	private AppSettings _copy = App.Settings.Clone();

	public SettingsPage()
	{
		InitializeComponent();
        //Connects copied settings to page controls
        BindingContext = _copy;
	}

    // Saves changes made to settings
    private async void Save_Clicked(object? sender, EventArgs e)
	{
        //Copies updated settings to main App settings
        App.Settings.CopyFrom(_copy);
        // Saves settings so they're kept when app closes
        App.Settings.Save();
		//increases version num to notify other parts of app settings changed
        App.SettingsVersion++;
		//Apply selected theme throughout app
		App.ApplyTheme();
		//return to previous page
		await Shell.Current.GoToAsync("..");
	}

	//cancel changes and returns to previous page
	private async void Cancel_Clicked(object? sender, EventArgs e)
	{
		await Shell.Current.GoToAsync("..");
	}

   
}