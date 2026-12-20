
namespace Pulse.Pages;

public partial class CabinetPage : ContentPage
{
    public CabinetPage()
    {
        InitializeComponent();
    }

    private async void OnMembershipClicked(object sender, EventArgs e)
    {
        await DisplayAlert(
            "Мой абонемент",
            "Ваш абонемент Pulse активен.\n\nТариф: Без ограничений\nКлуб: Pulse Black\nСтатус: Активен",
            "Понятно");
    }
}
