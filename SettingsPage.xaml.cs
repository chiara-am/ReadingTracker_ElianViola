
namespace ReadingTracker_ElianViola;

public partial class SettingsPage : ContentPage
{
    //true while we fill the controls, so it doesnt save bya accident
    private bool _loading = false;
    public SettingsPage()
	{
       
		InitializeComponent();
	}

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _loading = true;

        //load the saves values
        ThemeSwitch.IsToggled = Preferences.Default.Get("DarkTheme", false);
        SortByPicker.SelectedItem = Preferences.Default.Get("SortBy", "Title");
        CoverSizePicker.SelectedItem = Preferences.Default.Get("CoverSize", "Medium");

        _loading = false;
    }

    //setting 1: switch the whole app between light and dark theme
    private void ThemeSwitch_Toggled(object sender, ToggledEventArgs e)
    {
        if (_loading)
        {
            return;
        }

        Preferences.Default.Set("DarkTheme", ThemeSwitch.IsToggled);
        App.ApplyTheme();

    }

    //setting 2: save the default filter
    private void SortByPicker_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (_loading || SortByPicker.SelectedItem==null)
        {
            return;
        }

        Preferences.Default.Set("SortBy", SortByPicker.SelectedItem.ToString());
    }

    //settings 3: save the cover size
    private void CoverSizePicker_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (_loading || CoverSizePicker.SelectedItem == null)
        {
            return;
        }

        Preferences.Default.Set("CoverSize", CoverSizePicker.SelectedItem.ToString());
    }

}