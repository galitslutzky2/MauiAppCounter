namespace MauiAppCounter
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            Routing.RegisterRoute(nameof(ClickHistoryPage), typeof(ClickHistoryPage));
        }
    }
}
