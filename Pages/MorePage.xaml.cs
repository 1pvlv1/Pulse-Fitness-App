
namespace Pulse.Pages;

public partial class MorePage : ContentPage
{
    public MorePage()
    {
        InitializeComponent();
    }

    private async void OnClubClicked(object sender, EventArgs e)
    {
        await DisplayAlert(
            "Pulse Black",
            "Добро пожаловать в Pulse Black!\n\n" +
            "Это пространство для движения, энергии и новых достижений.\n\n" +
            "Здесь Вы можете заниматься самостоятельно, посещать групповые тренировки и работать с персональными тренерами.",
            "Понятно");
    }

    private async void OnContactsClicked(object sender, EventArgs e)
    {
        await DisplayAlert(
            "Контакты",
            "Pulse Black\n\n" +
            "Телефон: информация уточняется\n" +
            "Адрес: информация уточняется\n\n" +
            "Будем рады ответить на Ваши вопросы!",
            "Понятно");
    }

    private async void OnRulesClicked(object sender, EventArgs e)
    {
        await DisplayAlert(
            "Правила клуба",
            "Основные правила посещения:\n\n" +
            "• Соблюдайте чистоту и порядок.\n" +
            "• Используйте спортивную форму.\n" +
            "• Бережно относитесь к оборудованию.\n" +
            "• Соблюдайте рекомендации тренеров.\n" +
            "• Уважайте других посетителей клуба.",
            "Понятно");
    }

    private async void OnSettingsClicked(object sender, EventArgs e)
    {
        await DisplayAlert(
            "Настройки",
            "Раздел настроек приложения.\n\nДополнительные параметры появятся в следующих версиях.",
            "Понятно");
    }

    private async void OnHelpClicked(object sender, EventArgs e)
    {
        await DisplayAlert(
            "Помощь и поддержка",
            "Если у Вас возникли вопросы по работе приложения или посещению клуба, обратитесь к администрации Pulse Black.",
            "Понятно");
    }
}
