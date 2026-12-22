using System.Text.Json;
using ReadingTracker_ElianViola.Models;

namespace ReadingTracker_ElianViola
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }

     

        private async void SearchButton_Clicked(object sender, EventArgs e) //async to dont freeze the screen
        {
            //read the text and removes spaces (?? stops a crash is the text is null)
            string searchText = (SearchEntry.Text ?? "").Trim();

            //check if box is rmpty or only has spaces
            if (string.IsNullOrWhiteSpace(searchText)) {
                //display error label
                ErrorLabel.Text = "Please enter a book title.";
                return;
            }

            //escalpe texy so spaces and symmbols are safe in web address
            string safeText = Uri.EscapeDataString(searchText);

            //build the webaddress, only ask for fields needed
            string url = "https://openlibrary.org/search.json?title=" + safeText
                + "&fields=key,title,author_name,first_publish_year,cover_i,edition_count,number_of_pages_median"
                + "&limit=20"; //limit to 20 books

           
            ErrorLabel.Text = "Searching...";

            //disabled search button
            SearchButton.IsEnabled = false;

            try
            {

                //send request with the shared http client
                // using var response = await App.Http.GetAsync(url); //using cleans the response when done

                //if this search was done before, use the saves file
                string cachePath = GetCachePath(searchText);
                String json = "";

                //chech the request worked
                //  if (!response.IsSuccessStatusCode)
                if (File.Exists(cachePath))
                {
                    json = await File.ReadAllTextAsync(cachePath);
                }

                if (json == "")
                {

                    using var response = await App.Http.GetAsync(url);

                    if (!response.IsSuccessStatusCode)
                    {
                        ErrorLabel.Text = "Could not reach Open Libary. Try Again";
                        return;
                    }

                    //read the reply as text
                    json = await response.Content.ReadAsStringAsync();

                    //save a copy do the search can be reused
                    await File.WriteAllTextAsync(cachePath, json);
                }

                //turn json text into a search response object(deserialize)
                SearchResponse? data = JsonSerializer.Deserialize<SearchResponse>(json);

                //check if we really got response back
               if(data==null || data.Books.Count==0)
               {

                    ErrorLabel.Text = "No books found";
                    return;
                }

                //pass it to the list of books to the collection view
                ResultView.ItemsSource = data.Books;

                //show how many books came back
                ErrorLabel.Text = "Found " + data.Books.Count + " books";

            }
            catch (Exception)
            {

                //error connecting, not internet, timeout,etc
                //app should not crash
                ErrorLabel.Text = "Something went wrong";

            }
            finally 
            {
                //finally always runs so the buttion will always come back
                SearchButton.IsEnabled = true;
            }



            //clear error label
            //ErrorLabel.Text = ""; 
        }


        //runs when the user taps a book in the list
        private async void ResultView_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            //check a book was really selected 
            // checks the type and gives a variable
            if (e.CurrentSelection.Count==0 || e.CurrentSelection[0] is not BookResult book)
            {
                return;
            }

            //put the book in a dictionary, the book must match the queryproperty 
            //on detail page
            Dictionary<string, object> parameters = new Dictionary<string, object>
            {
                { "Book", book}

            };


            //open the details page
            await Shell.Current.GoToAsync("details", parameters);

            //clear the selection so the same book can be tapped again
            ResultView.SelectedItem = null;

        }

        //builds the cache file path for a search text
        private string GetCachePath( string searchText) {

            //keep only letters and digits so the file name is safe
            string safe =  "";
            foreach (char c in searchText.ToLower()) {
                if (char.IsLetterOrDigit(c))
                {
                    safe += c;
                }
            }
            return Path.Combine(FileSystem.Current.AppDataDirectory, "search2_" + safe + ".json");
        }
    
    




    }
}
