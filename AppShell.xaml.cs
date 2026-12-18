namespace ReadingTracker_ElianViola
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            //tell the shell the name of the detail page
            Routing.RegisterRoute("details",typeof(BookDetailPage));
            //tell shell og the edit page
            Routing.RegisterRoute("libraryedit", typeof(LibraryEditPage));

        }
    }
}
