namespace ReadingTracker_ElianViola;

using ReadingTracker_ElianViola.Models;

public partial class StatsPage : ContentPage
{
	public StatsPage()
	{
		InitializeComponent();
	}

    //runs every time the user opens the stats tab
    protected override void OnAppearing()
    {
        base.OnAppearing();

        //load the saved goal
        int goal = Preferences.Default.Get("ReadingGoal", 0);
        GoalEntry.Text = goal.ToString();
        UpdateStats();
    }

    private void UpdateStats()
    {

        int want = 0;
        int reading = 0;
        int completed = 0;
        int ratingTotal = 0;

        foreach (LibraryBook book in App.Library) 
        {

            if (book.Status == "Want to read")
            {
                want++;
            } else if (book.Status == "Currently Reading")
            {
                reading++;
            } else if (book.Status == "Completed")
            {
                completed++;
                ratingTotal += book.Rating;
            }       
        }

        TotalLabel.Text = "Books in library: " + App.Library.Count;
        WantLabel.Text = "Want to Read: " +want;
        ReadingLabel.Text = "Currently Reading: " + reading;
        CompletedLabel.Text = "Completed: " + completed;

        //average rating of completed books 
        if (completed > 0) {
            double average = (double)ratingTotal / completed;
            AverageLabel.Text = "Average rating: " + average.ToString("f1");
        }
        else
        {
            AverageLabel.Text = "Average rating: no completed books yet";
        }

        //progress towards goal
        int savedGoal = Preferences.Default.Get("ReadingGoal", 0);

        if (savedGoal > 0)
        {
            GoalLabel.Text = completed + " of " + savedGoal + " books completed";
            //progress must be between 0 and 1
            GoalProgress.Progress = Math.Min(1.0, (double)completed / savedGoal);
        }
        else {
            GoalLabel.Text = "Set a goal to track yoour progress";
            //progress must be between 0 and 1
            GoalProgress.Progress = 0;
        }


        //count completed books per month
        Dictionary<string, int> months = new Dictionary<string, int>();
        Dictionary<string, int> authors = new Dictionary<string, int>();

        foreach(LibraryBook book in App.Library)
        {
            if (book.Status != "Completed") 
            {
                continue;
            }

            //motnh count
            if (book.CompleteMonth != "")
            { 
                if(months.ContainsKey(book.CompleteMonth))
                {
                    months[book.CompleteMonth]++;
                }
                else
                {
                    months[book.CompleteMonth] = 1;
                }
            }

            //author count
            if (authors.ContainsKey(book.AuthorLabel))
            {
                authors[book.AuthorLabel]++;
            }
            else
            {
                authors[book.AuthorLabel] = 1;
            }
        }


        //build the text one line per month
        string monthText = "";
        foreach(string month in months.Keys.OrderBy(m => m))
        {
            monthText += month + ":" + months[month] + "book(s)\n";
        }

        MonthlyLabel.Text = monthText == "" ? "No completed books yet" : monthText.TrimEnd();

        //most read author
        if (authors.Count > 0)
        {

            string top = authors.OrderByDescending(a => a.Value).First().Key;
            AuthorStatsLabel.Text = "Most read author: " + top;
        }
        else
        {
            AuthorStatsLabel.Text = "Most read author: none yet";
        }

    }
    private void SaveGoalButton_Clicked(object sender, EventArgs e)
    {
        if (!int.TryParse(GoalEntry.Text, out int goal)) {
            MessageLabel.Text = "Goal must be a whole number of 1 or more";
            return;
        }

        MessageLabel.Text = "";

        //save the goal so it is resorted when the app restarts
        Preferences.Default.Set("ReadingGoal", goal);

        UpdateStats();
    }


}