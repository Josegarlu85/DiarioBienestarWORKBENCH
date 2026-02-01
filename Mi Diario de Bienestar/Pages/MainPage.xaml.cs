using Microsoft.Maui.Controls;
using Microsoft.Maui.Storage;
using Mi_Diario_de_Bienestar.Data;
using Mi_Diario_de_Bienestar.Models;

namespace Mi_Diario_de_Bienestar.Pages
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
            CargarNombre();
        }

        private void CargarNombre()
        {
            string nombre = Preferences.Get("NombreUsuario", string.Empty);

            if (string.IsNullOrWhiteSpace(nombre))
                LblSaludo.Text = "¡Hola!";
            else
                LblSaludo.Text = $"¡Hola, {nombre}! ";
        }

        private async void Button_Clicked(object sender, EventArgs e)
        {
            string result = await DisplayPromptAsync(
                "Nombre",
                "Introduce tu nombre:");

            if (!string.IsNullOrWhiteSpace(result))
            {
                Preferences.Set("NombreUsuario", result);
                CargarNombre();
            }
        }

        // Cargar registros al mostrarse la página
        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await LoadEntradasAsync();
        }

        private async Task LoadEntradasAsync()
        {
            try
            {
                var db = new DatabaseService();
                await db.InitializeAsync(); // asegura la tabla si es necesario

                var registros = await db.GetAllAsync();

                // Asignar la lista al CollectionView
                CvEntradas.ItemsSource = registros;

                // Mensaje si no hay registros
                if (registros == null || registros.Count == 0)
                {
                    LblBusquedaResultado.Text = "No hay registros.";
                }
                else
                {
                    LblBusquedaResultado.Text = string.Empty;
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"Error al cargar registros: {ex.Message}", "OK");
            }
        }



        // Manejador para el botón Buscar por Id
        private async void BtnBuscarPorId_Clicked(object sender, EventArgs e)
        {
            LblBusquedaResultado.Text = string.Empty;

            if (string.IsNullOrWhiteSpace(EntryIdSearch.Text))
            {
                LblBusquedaResultado.Text = "Introduce un Id.";
                return;
            }

            if (!int.TryParse(EntryIdSearch.Text.Trim(), out int id))
            {
                LblBusquedaResultado.Text = "Id inválido.";
                return;
            }

            try
            {
                var db = new DatabaseService();
                var registro = await db.GetByIdAsync(id);

                if (registro == null)
                {
                    LblBusquedaResultado.Text = $"No existe la entrada con Id {id}.";
                }
                else
                {
                    LblBusquedaResultado.Text =
                        $"Id: {registro.Id}\nFecha: {registro.FechaIso}\nDescripción: {registro.Descripcion}\nActividad física: {registro.ActividadFisica}\nEnergía: {registro.Energia}";
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"Error al buscar la entrada: {ex.Message}", "OK");
            }
        }
    }
}
