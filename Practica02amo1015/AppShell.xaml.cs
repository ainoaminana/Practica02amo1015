namespace Practica02amo1015
{
    /// <summary>
    /// Shell principal de la aplicación.
    /// Define la estructura de navegación y el menú.
    /// </summary>
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            // Aquí registraremos rutas para páginas que no están en el menú
            // como la página de detalles de animales.
            Routing.RegisterRoute("detalleAnimal", typeof(Views.DetalleAnimalPage));
        }
    }
}
