namespace ReadingTracker_GD.Views;

public partial class StatsPage : ContentPage
{
	public StatsPage()
	{
		InitializeComponent();
	}

	private async void Settings_Clicked(object sender, EventArgs e)
	{
		await Shell.Current.GoToAsync("settings");
    }
}