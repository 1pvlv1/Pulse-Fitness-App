
namespace Pulse.Pages;

public partial class TrainersPage : ContentPage
{
    public TrainersPage()
    {
        InitializeComponent();
    }

    private async void OnAlexanderClicked(object sender, EventArgs e)
    {
        await DisplayAlert(
            "Александр",
            "Специализация: функциональный тренинг.\n\n" +
            "Помогает развивать силу, выносливость и общую физическую подготовку.",
            "Понятно");
    }

    private async void OnMariaClicked(object sender, EventArgs e)
    {
        await DisplayAlert(
            "Мария",
            "Специализация: йога и растяжка.\n\n" +
            "Помогает улучшить гибкость, осанку и восстановить баланс тела.",
            "Понятно");
    }

    private async void OnDmitryClicked(object sender, EventArgs e)
    {
        await DisplayAlert(
            "Дмитрий",
            "Специализация: силовые тренировки.\n\n" +
            "Специализируется на силовой подготовке и работе над физической формой.",
            "Понятно");
    }
}
