
namespace Pulse.Pages;

public partial class ServicesPage : ContentPage
{
    public ServicesPage()
    {
        InitializeComponent();
    }

    private async void OnGymClicked(object sender, EventArgs e)
    {
        await DisplayAlert(
            "Тренажёрный зал",
            "Пространство для силовых и кардиотренировок.\n\n" +
            "В зале представлено оборудование для тренировки всех основных групп мышц.",
            "Понятно");
    }

    private async void OnGroupClicked(object sender, EventArgs e)
    {
        await DisplayAlert(
            "Групповые занятия",
            "В клубе доступны различные направления:\n\n" +
            "• Йога и растяжка\n" +
            "• Пилатес\n" +
            "• Функциональные тренировки\n" +
            "• Силовые занятия\n\n" +
            "Расписание доступно в разделе «Расписание».",
            "Понятно");
    }

    private async void OnPersonalClicked(object sender, EventArgs e)
    {
        await DisplayAlert(
            "Персональные тренировки",
            "Индивидуальные занятия с тренером помогут подобрать программу тренировок и двигаться к поставленным целям.",
            "Понятно");
    }

    private async void OnAdditionalClicked(object sender, EventArgs e)
    {
        await DisplayAlert(
            "Дополнительные услуги",
            "Дополнительные возможности клуба помогают сделать посещение ещё комфортнее.\n\nПодробная информация уточняется.",
            "Понятно");
    }
}
