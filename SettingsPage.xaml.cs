using Javax.Security.Auth;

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
        DefaultFilterPicker.SelectedItem = Preferences.Default.Get("DefaultFilter", "All");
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
    private void DefaultFilterPicker_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (_loading || DefaultFilterPicker.SelectedItem==null)
        {
            return;
        }

        Preferences.Default.Set("DefaultFilter",DefaultFilterPicker.SelectedItem.ToString());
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