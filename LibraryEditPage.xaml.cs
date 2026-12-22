using ReadingTracker_ElianViola.Models;
using System.IO.Pipelines;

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

        //fill the fields with the book information
        TitleLabel.Text = Book.Title;
        CoverImage.Source = Book.CoverUrl;
        StatusPicker.SelectedItem = Book.Status;

        CurrentPagesEntry.Text = Book.CurrentPage.ToString();

        // TotalPagesLabel.Text = Book.TotalPages.ToString();
        TotalPagesLabel.Text = "Total Pages: " + Book.TotalPages;

        RatingStepper.Value = Book.Rating;
        RatingLabel.Text = Book.Rating.ToString();
        ReviewEditor.Text = Book.Review;

        MessageLabel.Text = "";

        UpdateFields();
    }

    //runs when the save button is clicked
    private async void SaveButton_Clicked(object sender, EventArgs e)
    {
        if (Book == null)
        {
            return;
        }

        //an emtpy box counts as 0
        string currentText = string.IsNullOrWhiteSpace(CurrentPagesEntry.Text) ? "0" : CurrentPagesEntry.Text;
       // string totslText = string.IsNullOrWhiteSpace(CurrentPagesEntry.Text) ? "0" : CurrentPagesEntry.Text;

        //tryparse to check the text is a whole number
        if (!int.TryParse(currentText, out int currentPage))
        //|| !int.TryParse(totslText, out int totalpages))
        {
            MessageLabel.Text = "Pages must be a whole number";
            return;
        }

        //get total pages from the book
        int totalpages = Book.TotalPages;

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

        //read choosen status as text
        string status = StatusPicker.SelectedItem.ToString() ?? "Want to Read";

        //apply the rules for each status
        if (status == "Want to Read")
        {
            //nothing is read yet
            currentPage = 0;
        }
        else if (status == "Completed")
        {
            //completed meand everey page is read
            if (totalpages > 0)
            {
                currentPage = totalpages;
            }           
        }
           
        //everything is valid so update the book
        //same object as in app.library
        Book.Status = status;
        Book.CurrentPage = currentPage;
        Book.TotalPages = totalpages;

        //rating and review only count when the book is completed
        if (status == "Completed")
        {
            Book.Rating = (int)RatingStepper.Value;
            Book.Review = ReviewEditor.Text ?? "";
            //remember the month it was completed  (the first one only)
            if (Book.CompleteMonth == "")
            {
                Book.CompleteMonth = DateTime.Now.ToString("yyyy-MM");
            }
        }
        else
        {
            Book.Rating = 0;
            Book.Review = "";
            Book.CompleteMonth = "";

        }


        //save the whole library to the Json File
        await App.SaveLibraryAsync();
        //go back to the library tab
        await Shell.Current.GoToAsync("..");

    }

    private async void CancelButton_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }

    private void RatingStepper_ValueChanged(object sender, ValueChangedEventArgs e)
    {
        RatingLabel.Text = RatingStepper.Value.ToString();
    }

    //runs when the user picks differetn status
    private void StatusPicker_SelectedIndexChanged(object sender, EventArgs e)
    {
        //get the selected status
        string status = StatusPicker.SelectedItem?.ToString() ?? "";

        //if the book is no longer completed clear rating and review
        if (status != "Completed")
        {
            RatingLabel.Text = "0";
            RatingStepper.Value = 0;
            ReviewEditor.Text = "";

        }


        //update the fields
        UpdateFields();
    }


    //locks or unlocks the fields depending on the chosen status
    private void UpdateFields()
    {

        //the ? avoids a crahs if nothins is selected yet
        string status = StatusPicker.SelectedItem?.ToString() ?? "";

        bool reading = status == "Currently Reading";
        bool completed = status == "Completed";

        //current page is only editable while reading
        CurrentPagesEntry.IsEnabled = reading;

        //total pages needed while reading and when completed
        //  TotalPagesEntry.IsEnabled = reading || completed;

        //rating and reviews when book is completed
        RatingStepper.IsEnabled = completed;
        ReviewEditor.IsEnabled = completed;

        //completed means every page has been read
        if (completed && Book != null && Book.TotalPages>0)
        {
            CurrentPagesEntry.Text = Book.TotalPages.ToString();
        }

        //want to read means no pages has been read
        if (status == "Want to Read")
        {
            CurrentPagesEntry.Text = "0";
        }
    }

    private async void RemoveButton_Clicked(object sender, EventArgs e)
    {
        if (Book == null)
        {
            return;
        }

        //remove the book from the shared library list
        App.Library.Remove(Book);

        //save the update library
        await App.SaveLibraryAsync();

        //return to the library page
        await Shell.Current.GoToAsync("..");

    }

    private async void ChangeCoverButton_Clicked(object sender, EventArgs e)
    {
        if (Book == null)
        {
            return;
        }

        try
        {
            //only show image files
            PickOptions options = new()
            {
                PickerTitle = "Please select a cover image",
                FileTypes = FilePickerFileType.Images
            };

            FileResult? result = await FilePicker.Default.PickAsync(options);

            //the user cancelled
            if (result == null)
            {
                return;
            }

            //check the extension
            string name = result.FileName.ToLower();
            if (!name.EndsWith(".jpg") && !name.EndsWith(".jpeg")
                 && !name.EndsWith(".png"))
            {

                MessageLabel.Text = "Please choose a jpg or png image";
                return;

            }
            //copy the file into the app own folder one file per book
            string safeKey = Book.Key.Replace("/", "_");
            string fileName = "cover" + safeKey + Path.GetExtension(result.FileName);
            string path = Path.Combine(FileSystem.AppDataDirectory, fileName);

            using Stream input = await result.OpenReadAsync();
            using FileStream output = File.Create(path);
            await input.CopyToAsync(output);

            //remember the file name on the book and save the library
            Book.CustomCover = fileName;
            await App.SaveLibraryAsync();

            MessageLabel.Text = "";
            CoverImage.Source = Book.CoverUrl;
        }
        catch (Exception)
        {
            MessageLabel.Text = "Could not load the image";
        }
    }

    private async void ResetCoverButton_Clicked(object sender, EventArgs e)
    {
        if (Book == null)
        {
            return;
        }

        //nothing to reset if np custom cover was chosen
        if (Book.CustomCover == "")
        {
            MessageLabel.Text = "This book already uses the original cover";
            return;
        }
        try
        {
            //delete the picked image from the app folder
            string path = Path.Combine(FileSystem.AppDataDirectory, Book.CustomCover);
            if (File.Exists(path))
            {
                File.Delete(path);
            }
        }
        catch (Exception)
        {
            //if the file cannot be deleted we still go back to the original
        }

        //forget the customer cover save and show the open library one
        Book.CustomCover = "";
        await App.SaveLibraryAsync();

        MessageLabel.Text = "";
        CoverImage.Source = Book.CoverUrl;


    }

    // private void TotalPagesEntry_TextChanged(object sender, TextChangedEventArgs e)
    //  {
    //if book is completed the current page equals the total pages
    //     string status = StatusPicker.SelectedItem?.ToString() ?? "";
    //      if (status == "Completed")
    //     {
    //        CurrentPagesEntry.Text = TotalPagesEntry.Text;
    //    }
    // }
}