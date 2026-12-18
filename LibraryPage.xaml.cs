namespace ReadingTracker_ElianViola;

using ReadingTracker_ElianViola.Models;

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

        //refresh the list and show any newly added book
        LibraryCollection.ItemsSource = null;
        LibraryCollection.ItemsSource = App.Library;
    }

    //runs when the user taps a book in the library
    private async void LibraryCollection_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {

        //clearing the selection fires this again
        if (e.CurrentSelection.Count == 0)
        {
            return;
        }

        //get the tapped book
        LibraryBook? book = e.CurrentSelection[0] as LibraryBook;
        if (book == null)
        {
            return;
        }

        //put the book in a dictionary with the name "LibraryBook"
        Dictionary<string, object> parameters = new Dictionary<string, object>
        {
            { "LibraryBook", book }
        };

        //open the edit page and send the book with it
        await Shell.Current.GoToAsync("libraryedit", parameters);

        //library so the same book can be tapped again
        LibraryCollection.SelectedItem = null;



    }

}