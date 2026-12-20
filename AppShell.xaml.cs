
namespace Pulse
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            Routing.RegisterRoute(
                nameof(Pages.TrainersPage),
                typeof(Pages.TrainersPage));

            Routing.RegisterRoute(
                nameof(Pages.ServicesPage),
                typeof(Pages.ServicesPage));
        }
    }
}
