using MauiAppCounter.Services;
using Microsoft.Extensions.DependencyInjection;

namespace MauiAppCounter
{
    public partial class MainPage : ContentPage
    {
        int count = 0;
        private readonly DatabaseService? _db;

        public MainPage()
        {
            InitializeComponent();
            _db = Application.Current?.Handler?.MauiContext?.Services.GetService<DatabaseService>();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            if (_db is null)
            {
                UpdateLabel();
                return;
            }

            count = await _db.GetCountAsync();
            UpdateLabel();
        }

        private async void OnCounterClickedP(object sender, EventArgs e)
        {
            count++;
            UpdateLabel();
            if (_db is not null)
            {
                await _db.RecordClickAsync(+1);
                count = await _db.GetCountAsync();
                UpdateLabel();
            }

          //  SemanticScreenReader.Announce(CounterBtn.Text);
        }

        private async void OnCounterClickedM(object sender, EventArgs e)
        {
            if (count == 0) return;
            count--;
            UpdateLabel();
            if (_db is not null)
            {
                await _db.RecordClickAsync(-1);
                count = await _db.GetCountAsync();
                UpdateLabel();
            }
        }

        private async void OnTimesDetailsClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync(nameof(ClickHistoryPage));
        }

        private async void OnResetClicked(object sender, EventArgs e)
        {
            count = 0;
            UpdateLabel();

            if (_db is not null)
                await _db.ResetCounterAndHistoryAsync();
        }

        private void UpdateLabel()
        {
            CounterLbl.Text = count == 1 ? $"{count} time" : $"{count} times";
        }
    }

}
