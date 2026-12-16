namespace ReadingTracker_ElianViola;

public partial class BookDetailPage : ContentPage
{
	public BookDetailPage()
	{
		InitializeComponent();
	}

    private async void BackButton_Clicked(object sender, EventArgs e)
    {
		await Shell.Current.GoToAsync("..");
    }

   
}