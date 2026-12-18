using ReadingTracker_ElianViola.Models;

namespace ReadingTracker_ElianViola;

//shell copies the values named "librarybook" into the book property
[QueryProperty(nameof(Book), "LibraryBook")]
public partial class LibraryEditPage : ContentPage
{
    //the book we are editing, the same object as in app.library
    public LibraryBook? Book { get; set; }
    public LibraryEditPage()
    {
        InitializeComponent();
    }

    //the book arries after the constructor,so the screen fills here
    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (Book == null)
        {
            return;
        }

        TitleLabel.Text = Book.Title;
        StatusPicker.SelectedItem = Book.Status;
        CurrentPagesEntry.Text = Book.CurrentPage.ToString();
        TotalPagesEntry.Text = Book.TotalPages.ToString();
        RatingStepper.Value = Book.Rating;
        RatingLabel.Text = Book.Rating.ToString();
        ReviewEditor.Text = Book.Review;
        MessageLabel.Text = "";
    }

    //runs when the save button is clicked
    private async void SaveButton_Clicked(object sender, EventArgs e)
    {
        if (Book == null)
        {
            return;
        }

        //tryparse to check the text is a whole number
        if (!int.TryParse(CurrentPagesEntry.Text, out int currentPage)
            || !int.TryParse(TotalPagesEntry.Text, out int totalpages))
        {
            MessageLabel.Text = "Pages must be a whole number";
            return;
        }

        //pages cannot be negative
        if (currentPage < 0 || totalpages < 0)
        {
            MessageLabel.Text = "Pages cannot be negative";
            return;
        }

        //the current page cannot be bigger than the total pages
        if (totalpages > 0 && currentPage > totalpages)
        {
            MessageLabel.Text = "Current page cannot be bigger than the total pages";
            return;

        }

        //make sure a status was choosen
        if (StatusPicker.SelectedItem == null)
        {
            MessageLabel.Text = "Please choose a status";
            return;
        }

        //everythinh is valid so update the book
        //same object as in app.library
        Book.Status = StatusPicker.SelectedItem.ToString() ?? "Want to Read";
        Book.CurrentPage = currentPage;
        Book.TotalPages = totalpages;
        Book.Rating = (int)RatingStepper.Value;
        Book.Review = ReviewEditor.Text ?? "";


        //go back to the library tab
        await Shell.Current.GoToAsync("..");
        //save the whole library to the Json File
        await App.SaveLibraryAsync();


    }

    private async void CancelButton_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }

    private void RatingStepper_ValueChanged(object sender, ValueChangedEventArgs e)
    {
        RatingLabel.Text = RatingStepper.Value.ToString();
    }
}