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

            //clear error label
            ErrorLabel.Text = "";
        }
    }
}
