using Microsoft.Extensions.DependencyInjection;
using ReadingTracker_ElianViola.Models;

namespace ReadingTracker_ElianViola
{
    public partial class App : Application
    {
        //one Http client shared by the whole app
        public static HttpClient Http { get; } = new HttpClient();
     
        //one list of library books shared by the whole app
        public static List<LibraryBook> Library { get; } = new List<LibraryBook>();
        public App()
        {
            InitializeComponent();

            //open library 
            Http.DefaultRequestHeaders.UserAgent.ParseAdd("ReadingTracker_ElianaViola/1.0");
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }
    }
}