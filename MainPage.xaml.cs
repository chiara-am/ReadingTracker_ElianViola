namespace ReadingTracker_ElianViola
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }

     

        private void SearchButton_Clicked(object sender, EventArgs e)
        {
            //read the text and removes spaces (?? stops a crash is the text is null)
            string searchText = (SearchEntry.Text ?? "").Trim();

            //check if box is rmpty or only has spaces
            if (string.IsNullOrEmpty(searchText))
            {
                //display error label
                ErrorLabel.Text = "Please enter a book title.";
                return;
            }

            //escalpe texy so spaces and symmbols are safe in web address
            string safeText = Uri.EscapeDataString(searchText);

            //build the webaddress, only ask for fields needed
            string url = "https://openlibrary.org/search.json?title=" + safeText
                + "&fields=key,title,author_name,first_publish_year,cover,edition_count"
                + "&limit=10"; //limit to 10 books

            //clear error label
            ErrorLabel.Text = url;


            //clear error label
            //ErrorLabel.Text = ""; 
        }
    }
}
