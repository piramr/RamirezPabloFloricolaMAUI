using Microsoft.Extensions.DependencyInjection;

namespace RamirezPabloFloricolaMAUI
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(
            IActivationState? activationState)
        {
            return new Window(
                new NavigationPage(new MainPage()));
        }
    }
}
