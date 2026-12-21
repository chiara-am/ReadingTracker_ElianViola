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

	//runs when buttons clicked the add to library button
	private async void AddButton_Clicked(object sender, EventArgs e) {

		//if no book was sent, ther eis nothing to add
		if (Book==null) {
			return;
		}

		//check if book is already in the library
		foreach (LibraryBook item in App.Library) {

			if (item.Key== Book.Key) {
				await DisplayAlertAsync("Library", "This book is already in your library", "OK");
				return;
			}
		}

		//make the user own copy of the book, the search result itself is not changed
		LibraryBook newBook = new LibraryBook
		{

			Key = Book.Key,
			Title = Book.Title,
			AuthorLabel = Book.AuthorText,
			FirstPublishYear = Book.FirstPublishYear,
			CoverId = Book.CoverId,
			TotalPages= Book.TotalPages
		};

		//Add the copy to the shared list
		App.Library.Add(newBook);

		await DisplayAlertAsync("Library", "Book added successfully", "OK");
	
	
	
	
	
	}






}