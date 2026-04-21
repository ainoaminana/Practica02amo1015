using Microsoft.Maui.Controls;

namespace Practica02amo1015.Views
{
    /// <summary>
    /// Página de inicio de sesión de la aplicación.
    /// Permite acceder al Home mediante usuario y contraseña (y más adelante huella).
    /// </summary>
    public partial class LoginPage : ContentPage
    {
        /// <summary>
        /// Constructor de la página de login.
        /// Inicializa los componentes visuales definidos en XAML.
        /// </summary>
        public LoginPage()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Manejador del evento Clicked del botón de acceso.
        /// PLACEHOLDER: Aquí se validarán las credenciales para navegar al Home.
        /// </summary>
        private void OnLoginClicked(object sender, EventArgs e)
        {
            // TODO: Implementar validación de usuario/contraseña
            // y navegación al Home.
        }
    }
}
