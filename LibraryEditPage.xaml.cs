namespace ReadingTracker_ElianViola;

public partial class LibraryEditPage : ContentPage
{
	public LibraryEditPage()
	{
		InitializeComponent();
	}

    private void SaveButton_Clicked(object sender, EventArgs e)
    {

    }

    private async Task CancelButton_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }
}