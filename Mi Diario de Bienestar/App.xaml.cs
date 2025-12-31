using Microsoft.Maui.Controls;
using Mi_Diario_de_Bienestar.Data;

namespace Mi_Diario_de_Bienestar
{
    public partial class App : Application
    {
        public static DatabaseService Database { get; private set; }

        public App()
        {
            InitializeComponent();

            // Instancia del servicio MySQL
            Database = new DatabaseService();

            // Inicializar BD (crea tabla si no existe)
            _ = InicializarBaseDatos();

            // Página principal
            MainPage = new AppShell();
        }

        private async Task InicializarBaseDatos()
        {
            await Database.InitializeAsync();
        }
    }
}
