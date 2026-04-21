using Practica02amo1015.Views;

namespace Practica02amo1015
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            // Empezamos en Login
            MainPage = new NavigationPage(new LoginPage());
        }
    }
}
