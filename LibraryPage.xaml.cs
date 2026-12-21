namespace ReadingTracker_ElianViola;

using ReadingTracker_ElianViola.Models;

public partial class LibraryPage : ContentPage
{
    public LibraryPage()
    {
        InitializeComponent();

        //display the book stored in the shared library list
        //LibraryCollection.ItemsSource = App.Library;
    }

    //runs when the library page is about to appear on screen
    protected override void OnAppearing()
    {
        base.OnAppearing();

        //refresh the list and show any newly added book
        //  LibraryCollection.ItemsSource = null;
        //  LibraryCollection.ItemsSource = App.Library;

        if (FilterPicker.SelectedIndex<0) {
            FilterPicker.SelectedIndex = 0;
        }
        
        //cover size setting
        string size = Preferences.Default.Get("CoverSize", "Small");
        Resources["CoverHeight"] = size == "Large" ? 140.0 : 80.0;

        //default filter settings, used when the pafe first opens
        if (FilterPicker.SelectedIndex < 0) {
            FilterPicker.SelectedItem = Preferences.Default.Get("DefaultFilter", "All");
            
            //if the saves text is not in the list use all
            if(FilterPicker.SelectedIndex < 0)
            {
                FilterPicker.SelectedIndex = 0;
            }
        }
        RefreshList();
    }

    private void RefreshList()
    {
        //stop if the filter is not ready yet
        if (FilterPicker.SelectedIndex<0) {
            return;
        }

        string search = (LibrarySearchEntry.Text ?? "").Trim().ToLower();
        string filter = FilterPicker.SelectedItem?.ToString() ?? "All";

        //a new list so app itself is never changed
        List<LibraryBook> shown = new List<LibraryBook>();
        foreach (LibraryBook book in App.Library)
        {
            //search the title must contain the typed text
            if (search !="" && !book.Title.ToLower().Contains(search)) {
                continue;
            }

            //filter the status must match unless is all
            if (filter != "All" && book.Status !=filter)
            {
                continue;
            }

            shown.Add(book);


        }

        LibraryCollection.ItemsSource = shown;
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

    private void LibrarySearchEntry_TextChanged(object sender, TextChangedEventArgs e)
    {
        RefreshList();
    }

    private void FilterPickerOptions_SelectedIndexChanged(object sender, EventArgs e)
    {
        RefreshList();
    }

  
}