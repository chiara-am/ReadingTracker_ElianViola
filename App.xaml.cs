using Microsoft.Extensions.DependencyInjection;

namespace ReadingTracker_ElianViola
{
    public partial class App : Application
    {
        //one Http client shared by the whole app
        public static HttpClient Http { get; } = new HttpClient();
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