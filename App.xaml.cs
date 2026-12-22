using Android.Webkit;
using Microsoft.Extensions.DependencyInjection;
using ReadingTracker_ElianViola.Models;
using System.Runtime.CompilerServices;
using System.Text.Json;

namespace ReadingTracker_ElianViola
{
    public partial class App : Application
    {
        //one Http client shared by the whole app
        public static HttpClient Http { get; } = new HttpClient();

        //one list of library books shared by the whole app
        public static List<LibraryBook> Library { get; } = new List<LibraryBook>();

        //options so the saves jason is easy to read
        private static readonly JsonSerializerOptions _jsonOptions =
            new JsonSerializerOptions { WriteIndented = true };
        public App()
        {
            InitializeComponent();

            //open library 
            Http.DefaultRequestHeaders.UserAgent.ParseAdd("ReadingTracker_ElianaViola/1.0");

            //Load the saved library when the app starts
            LoadLibrary();

            //apply the saved theme
            ApplyTheme();


        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }

        //the full path of the library.json in the app own data folder
        private static string GetLibraryPath()
        {
            return Path.Combine(FileSystem.Current.AppDataDirectory, "library.json");

        }


        //saves the whole library list to the file
        public static async Task SaveLibraryAsync()
        {

            //try catch so file problem never crashes the app
            try
            {
                //turn the list of books into Json Text
                String json = JsonSerializer.Serialize(Library, _jsonOptions);

                //write the text to te file, replacing the old file
                await File.WriteAllTextAsync(GetLibraryPath(), json);
            }
            catch (Exception ex)
            {

                System.Diagnostics.Debug.WriteLine(ex.Message);
            }
        }

        //loads the library from the file when the app starts
        public static void LoadLibrary()
        {
            string path = GetLibraryPath();

            //first run, if no file yet there is nothing to load
            if (!File.Exists(path))
            {
                return;
            }
            try
            {
                //read the json text and turn it back into a list of books
                string json = File.ReadAllText(path);
                List<LibraryBook>? loaded = JsonSerializer.Deserialize<List<LibraryBook>>(json);

                //deserialize can return null so check if it does
                if (loaded != null)
                {
                    Library.Clear();
                    foreach (LibraryBook book in loaded)
                    {
                        Library.Add(book);
                    }
                }

            }
            catch (Exception ex)
            {
                //if damaged fille ignore it and starts with an empty library
                System.Diagnostics.Debug.WriteLine(ex.Message);
            }

        }
    
        public static void ApplyTheme()
        {

            bool dark = Preferences.Default.Get("DarkTheme", false);

            //set app themme
            Application.Current!.UserAppTheme = dark
                ? AppTheme.Dark : AppTheme.Light;
            

            //dark and white theme has different colors
            if (dark)
            {
                //dark mode colors
                Application.Current.Resources["PageBackground"] = Colors.Black;
                Application.Current.Resources["CardColor"] = Color.FromArgb("#403640");
                Application.Current.Resources["MainTextColor"] = Color.FromArgb("#F7E9E7");
                Application.Current.Resources["AccentColor"] = Color.FromArgb("#D8A7B3");
                Application.Current.Resources["EntryBackground"] = Color.FromArgb("#514651");
                Application.Current.Resources["ButtonTextColor"] = Color.FromArgb("#29252B");
                 Application.Current.Resources["ButtonColor"] = Color.FromArgb("#C98798");
            }
            else 
            {
                //light mode colors
                Application.Current.Resources["PageBackground"] = Colors.White;
                Application.Current.Resources["CardColor"] = Color.FromArgb("#FFE5D9");
                Application.Current.Resources["MainTextColor"] = Color.FromArgb("#493B40");
                Application.Current.Resources["AccentColor"] = Color.FromArgb("#F4ACB7");
                Application.Current.Resources["EntryBackground"] = Color.FromArgb("#FFF9F6");
                Application.Current.Resources["ButtonColor"] = Color.FromArgb("#9D8189");
                Application.Current.Resources["ButtonTextColor"] = Colors.White;
            }


        }
    
    
    
    }
}