
namespace Pulse
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        // Переход к расписанию
        private async void OnWorkoutsClicked(object sender, TappedEventArgs e)
        {
            await Shell.Current.GoToAsync("//schedule");
        }

        // Переход к тренерам
        private async void OnTrainersClicked(object sender, TappedEventArgs e)
        {
            await Shell.Current.GoToAsync(nameof(Pages.TrainersPage));
        }

        // Переход к услугам
        private async void OnServicesClicked(object sender, TappedEventArgs e)
        {
            await Shell.Current.GoToAsync(nameof(Pages.ServicesPage));
        }

        // Переход к истории посещений
        private async void OnVisitsClicked(object sender, TappedEventArgs e)
        {
            await Shell.Current.GoToAsync("//cabinet");
        }
    }
}
