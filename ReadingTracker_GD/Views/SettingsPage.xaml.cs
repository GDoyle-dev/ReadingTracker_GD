using ReadingTracker_GD.Models;

namespace ReadingTracker_GD.Views;

public partial class SettingsPage : ContentPage
{
	private AppSettings _copy = App.Settings.Clone();

	public SettingsPage()
	{
		InitializeComponent();
		BindingContext = _copy;
	}

	private async void Save_Clicked(object? sender, EventArgs e)
	{
		App.Settings.CopyFrom(_copy);
		App.Settings.Save();
        App.SettingsVersion++;
		App.ApplyTheme();
		await Shell.Current.GoToAsync("..");
	}

	private async void Cancel_Clicked(object? sender, EventArgs e)
	{
		await Shell.Current.GoToAsync("..");
	}

   
}