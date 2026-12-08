
using System;
using System.Collections.Generic;
using System.Linq;
using RamirezPabloFloricolaMAUI.Data;

namespace RamirezPabloFloricolaMAUI
{
    public partial class ReporteRechazosPage : ContentPage
    {
        Floricola floricola;

        public ReporteRechazosPage()
        {
            InitializeComponent();

            floricola = new Floricola("floricola.db");
            floricola.CrearTablas();

            CargarRechazos();
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();

            CargarRechazos();
        }

        private void CargarRechazos()
        {
            List<ReporteRechazo> rechazos =
                floricola.LeerReporteRechazos();

            RechazosCollectionView.ItemsSource = rechazos;

            TotalRechazosLabel.Text =
                rechazos.Count.ToString();

            int cajasAfectadas = rechazos
                .Select(r => r.CajaId)
                .Distinct()
                .Count();

            CajasAfectadasLabel.Text =
                cajasAfectadas.ToString();
        }

        private async void cmdActualizar_Clicked(
            object? sender, EventArgs e)
        {
            try
            {
                CargarRechazos();

                await DisplayAlertAsync(
                    "Información",
                    "Reporte actualizado correctamente.",
                    "OK");
            }
            catch (Exception ex)
            {
                await DisplayAlertAsync(
                    "Error",
                    "No se pudo actualizar el reporte: " +
                    ex.Message,
                    "OK");
            }
        }

        private async void cmdVolver_Clicked(
            object? sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }
    }
}
