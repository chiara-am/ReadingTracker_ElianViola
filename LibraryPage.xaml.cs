namespace ReadingTracker_ElianViola;

public partial class LibraryPage : ContentPage
{
	public LibraryPage()
	{
		InitializeComponent();

		//display the book stored in the shared library list
		LibraryCollection.ItemsSource = App.Library;
	}

    //runs when the library page is about to appear on screen
    protected override void OnAppearing()
    {
        base.OnAppearing();

		//refresh the list show any newly added book
		LibraryCollection.ItemsSource = null;
		LibraryCollection.ItemsSource = App.Library;
    }







}