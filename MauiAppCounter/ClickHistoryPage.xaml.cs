using MauiAppCounter.Models;
using MauiAppCounter.Services;
using Microsoft.Extensions.DependencyInjection;

namespace MauiAppCounter;

public partial class ClickHistoryPage : ContentPage
{
    private readonly DatabaseService? _db;

    public ClickHistoryPage()
    {
        InitializeComponent();
        _db = Application.Current?.Handler?.MauiContext?.Services.GetService<DatabaseService>();

        EventsView.ItemTemplate = new DataTemplate(() =>
        {
            var label = new Label
            {
                FontSize = 16,
                Margin = new Thickness(0, 6)
            };

            label.SetBinding(Label.TextProperty, new Binding("."));
            return label;
        });
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (_db is null)
        {
            EventsView.ItemsSource = Array.Empty<string>();
            return;
        }

        var events = await _db.GetClickEventsDescendingAsync();
        EventsView.ItemsSource = events.Select(FormatEvent).ToList();
    }

    private static string FormatEvent(CounterEvent e)
    {
        var local = e.ClickedAt.ToLocalTime();
        var kind = e.Delta >= 0 ? "+" : "";
        return $"{local:yyyy-MM-dd HH:mm:ss} ({kind}{e.Delta})";
    }
}
