
using System;
using RamirezPabloFloricolaMAUI.Clase;
using RamirezPabloFloricolaMAUI.Data;

namespace RamirezPabloFloricolaMAUI
{
    public partial class MainPage : ContentPage
    {
        Floricola floricola;

        public MainPage()
        {
            InitializeComponent();

            floricola = new Floricola("floricola.db");
            floricola.CrearTablas();

            CargarCajas();
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();

            CargarCajas();
        }

        private void CargarCajas()
        {
            CajasCollectionView.ItemsSource =
                floricola.LeerCajas();
        }

        private async void cmdCrearCaja_Clicked(
            object? sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(ClienteEntry.Text))
                {
                    await DisplayAlertAsync(
                        "Error",
                        "Ingrese el nombre del cliente.",
                        "OK");
                    return;
                }

                if (TipoCajaPicker.SelectedIndex == -1)
                {
                    await DisplayAlertAsync(
                        "Error",
                        "Seleccione el tipo de caja QB o HB.",
                        "OK");
                    return;
                }

                if (string.IsNullOrWhiteSpace(CodigoEntry.Text))
                {
                    await DisplayAlertAsync(
                        "Error",
                        "Ingrese el código de etiqueta.",
                        "OK");
                    return;
                }

                Caja nuevaCaja = new Caja
                {
                    Cliente = ClienteEntry.Text.Trim(),
                    TipoCaja = TipoCajaPicker.SelectedItem.ToString()!,
                    CodigoEtiqueta = CodigoEntry.Text.Trim(),
                    Estado = "Armando"
                };

                floricola.InsertarCaja(nuevaCaja);

                LimpiarCampos();
                CargarCajas();

                await DisplayAlertAsync(
                    "Información",
                    "Caja registrada correctamente.",
                    "OK");
            }
            catch (Exception ex)
            {
                await DisplayAlertAsync(
                    "Error",
                    "No se pudo registrar la caja: " + ex.Message,
                    "OK");
            }
        }

        private async void cmdLeerCajas_Clicked(
            object? sender, EventArgs e)
        {
            try
            {
                CargarCajas();

                await DisplayAlertAsync(
                    "Información",
                    "Cajas cargadas correctamente.",
                    "OK");
            }
            catch (Exception ex)
            {
                await DisplayAlertAsync(
                    "Error",
                    "Error al consultar las cajas: " + ex.Message,
                    "OK");
            }
        }

        private void LimpiarCampos()
        {
            ClienteEntry.Text = "";
            TipoCajaPicker.SelectedIndex = -1;
            CodigoEntry.Text = "";
            CajasCollectionView.SelectedItem = null;
        }

        private async void CajasCollectionView_SelectionChanged(
            object? sender, SelectionChangedEventArgs e)
        {
            if (e.CurrentSelection.Count > 0)
            {
                Caja? caja = e.CurrentSelection[0] as Caja;

                if (caja != null)
                {
                    CajasCollectionView.SelectedItem = null;

                    try
                    {
                        await Navigation.PushAsync(
                            new CajaDetallePage(caja.Id));
                    }
                    catch (Exception ex)
                    {
                        await DisplayAlertAsync(
                            "Error",
                            "No se pudo abrir la caja: " + ex.Message,
                            "OK");
                    }
                }
            }
        }

        private async void cmdVariedades_Clicked(
            object? sender, EventArgs e)
        {
            try
            {
                await Navigation.PushAsync(
                    new VariedadesPage());
            }
            catch (Exception ex)
            {
                await DisplayAlertAsync(
                    "Error",
                    "No se pudo abrir Variedades: " + ex.Message,
                    "OK");
            }
        }

        private async void cmdReporte_Clicked(
            object? sender, EventArgs e)
        {
            try
            {
                await Navigation.PushAsync(
                    new ReporteRechazosPage());
            }
            catch (Exception ex)
            {
                await DisplayAlertAsync(
                    "Error",
                    "No se pudo abrir el reporte: " + ex.Message,
                    "OK");
            }
        }
    }
}
