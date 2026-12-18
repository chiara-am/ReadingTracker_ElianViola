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

    private async void CancelButton_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }
}