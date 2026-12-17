using ReadingTracker_ElianViola.Models;

namespace ReadingTracker_ElianViola;

//shell copies the value with the key book into the book property
[QueryProperty(nameof(Book), "Book")]
public partial class BookDetailPage : ContentPage
{


		//holds the book that was sent from the search page
		public BookResult? Book { get; set; }
		public BookDetailPage()
		{
			InitializeComponent();
		}

		//runs when the page is about to show on screen
		//the book arrives after the constructor, to use it here
		protected override void OnAppearing()
		{
			base.OnAppearing();

			//Do nothing if no book was sent
			if (Book == null)
			{
				return;
			}


        //fill the labels and the pictures form the book
        TitleLabel.Text = Book.Title;
		AuthorLabel.Text = Book.AuthorText;
		YearLabel.Text = "First Published: " + Book.FirstPublishYear;
		EditionsLabel.Text = "Editions: " + Book.EditionCount;


		//show the big cover
		CoverImage.Source = Book.CoverUrl;


    }
	
	//runs when the user presses back button
    private async void BackButton_Clicked(object sender, EventArgs e)
    {
		await Shell.Current.GoToAsync("..");
    }

   
}