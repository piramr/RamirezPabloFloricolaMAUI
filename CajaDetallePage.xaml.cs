
using System;
using System.Collections.Generic;
using RamirezPabloFloricolaMAUI.Clase;
using RamirezPabloFloricolaMAUI.Data;

namespace RamirezPabloFloricolaMAUI
{
    public partial class CajaDetallePage : ContentPage
    {
        Floricola floricola;
        int cajaId;
        bool cajaCerrada;

        public CajaDetallePage(int id)
        {
            InitializeComponent();

            cajaId = id;

            floricola = new Floricola("floricola.db");
            floricola.CrearTablas();

            CargarDatos();
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();

            CargarDatos();
        }

        private void CargarDatos()
        {
            Caja? caja = floricola.LeerCajaPorId(cajaId);

            if (caja == null)
            {
                return;
            }

            IdEntry.Text = caja.Id.ToString();
            ClienteEntry.Text = caja.Cliente;
            CodigoEntry.Text = caja.CodigoEtiqueta;

            TipoCajaPicker.SelectedIndex =
                caja.TipoCaja == "QB" ? 0 : 1;

            EstadoLabel.Text = "Estado: " + caja.Estado;

            FechaCierreLabel.Text = caja.FechaCierre == null
                ? "Fecha de cierre: Sin cerrar"
                : "Fecha de cierre: " +
                  caja.FechaCierre.Value.ToString("dd/MM/yyyy HH:mm");

            MotivoLabel.Text =
                string.IsNullOrWhiteSpace(caja.MotivoReapertura)
                ? ""
                : "Último motivo de reapertura: " +
                  caja.MotivoReapertura;

            cajaCerrada = caja.Estado == "Cerrada";

            ClienteEntry.IsEnabled = !cajaCerrada;
            CodigoEntry.IsEnabled = !cajaCerrada;
            TipoCajaPicker.IsEnabled = !cajaCerrada;
            cmdGuardar.IsEnabled = !cajaCerrada;
            cmdNuevoBonche.IsEnabled = !cajaCerrada;

            cmdCerrar.IsEnabled = !cajaCerrada;
            cmdReabrir.IsEnabled = cajaCerrada;

            CargarBonches();
            CargarResumen(caja.TipoCaja);
        }

        private void CargarBonches()
        {
            List<Bonche> bonches =
                floricola.LeerBonchesPorCaja(cajaId);

            List<BoncheVista> lista = new List<BoncheVista>();

            foreach (Bonche bonche in bonches)
            {
                Variedad? variedad =
                    floricola.LeerVariedadPorId(bonche.VariedadId);

                BoncheVista item = new BoncheVista
                {
                    Id = bonche.Id,
                    VariedadNombre = variedad?.Nombre ?? "Sin variedad",
                    Bloque = bonche.Bloque,
                    Cosechador = bonche.Cosechador,
                    LongitudCm = bonche.LongitudCm,
                    Tallos = bonche.Tallos,
                    EstadoBonche = bonche.Rechazado
                        ? "RECHAZADO"
                        : "ACEPTADO",
                    CausaRechazo = bonche.Rechazado
                        ? "Causa: " + bonche.CausaRechazo
                        : ""
                };

                lista.Add(item);
            }

            BonchesCollectionView.ItemsSource = lista;
        }

        private void CargarResumen(string tipoCaja)
        {
            ResumenCaja resumen =
                floricola.ObtenerResumenCaja(cajaId);

            TotalBonchesLabel.Text =
                resumen.TotalBonches.ToString();

            AceptadosLabel.Text =
                resumen.BonchesAceptados.ToString();

            RechazadosLabel.Text =
                resumen.BonchesRechazados.ToString();

            TotalTallosLabel.Text =
                resumen.TotalTallos.ToString();

            VariedadesLabel.Text =
                resumen.VariedadesDistintas.ToString();

            int limite = tipoCaja == "QB" ? 4 : 8;

            LimiteLabel.Text =
                "Capacidad: " +
                resumen.BonchesAceptados + " / " +
                limite + " bonches aceptados";
        }

        private async void cmdGuardar_Clicked(
            object? sender, EventArgs e)
        {
            try
            {
                Caja? actual = floricola.LeerCajaPorId(cajaId);

                if (actual == null)
                {
                    await DisplayAlertAsync(
                        "Error",
                        "La caja no existe.",
                        "OK");
                    return;
                }

                if (actual.Estado == "Cerrada")
                {
                    await DisplayAlertAsync(
                        "Error",
                        "Primero debe reabrir la caja.",
                        "OK");
                    return;
                }

                if (TipoCajaPicker.SelectedIndex == -1)
                {
                    await DisplayAlertAsync(
                        "Error",
                        "Seleccione un tipo de caja.",
                        "OK");
                    return;
                }

                Caja caja = new Caja
                {
                    Id = cajaId,
                    Cliente = ClienteEntry.Text?.Trim() ?? "",
                    TipoCaja = TipoCajaPicker.SelectedItem?.ToString() ?? "",
                    CodigoEtiqueta = CodigoEntry.Text?.Trim() ?? ""
                };

                bool actualizado = floricola.ActualizarCaja(caja);

                if (actualizado)
                {
                    CargarDatos();

                    await DisplayAlertAsync(
                        "Éxito",
                        "Datos de la caja actualizados.",
                        "OK");
                }
            }
            catch (Exception ex)
            {
                await DisplayAlertAsync(
                    "Error",
                    ex.Message,
                    "OK");
            }
        }

        private async void cmdNuevoBonche_Clicked(
            object? sender, EventArgs e)
        {
            try
            {
                Caja? caja = floricola.LeerCajaPorId(cajaId);

                if (caja == null || caja.Estado == "Cerrada")
                {
                    await DisplayAlertAsync(
                        "Error",
                        "No se pueden registrar bonches en una caja cerrada.",
                        "OK");
                    return;
                }

                await Navigation.PushAsync(
                    new BonchePage(cajaId));
            }
            catch (Exception ex)
            {
                await DisplayAlertAsync(
                    "Error",
                    ex.Message,
                    "OK");
            }
        }

        private async void BonchesCollectionView_SelectionChanged(
            object? sender, SelectionChangedEventArgs e)
        {
            if (e.CurrentSelection.Count > 0)
            {
                BoncheVista? bonche =
                    e.CurrentSelection[0] as BoncheVista;

                if (bonche != null)
                {
                    BonchesCollectionView.SelectedItem = null;

                    try
                    {
                        await Navigation.PushAsync(
                            new BonchePage(cajaId, bonche.Id));
                    }
                    catch (Exception ex)
                    {
                        await DisplayAlertAsync(
                            "Error",
                            ex.Message,
                            "OK");
                    }
                }
            }
        }

        private async void cmdCerrar_Clicked(
            object? sender, EventArgs e)
        {
            try
            {
                bool confirmar = await DisplayAlertAsync(
                    "Cerrar caja",
                    "¿Está seguro de cerrar esta caja? No podrá editarla sin reabrirla.",
                    "Sí, cerrar",
                    "Cancelar");

                if (!confirmar)
                {
                    return;
                }

                floricola.CerrarCaja(cajaId);
                CargarDatos();

                await DisplayAlertAsync(
                    "Éxito",
                    "Caja cerrada correctamente.",
                    "OK");
            }
            catch (Exception ex)
            {
                await DisplayAlertAsync(
                    "Error",
                    ex.Message,
                    "OK");
            }
        }

        private async void cmdReabrir_Clicked(
            object? sender, EventArgs e)
        {
            try
            {
                string? motivo = await DisplayPromptAsync(
                    "Reabrir caja",
                    "Ingrese el motivo obligatorio de reapertura:",
                    "Reabrir",
                    "Cancelar",
                    "Motivo de reapertura");

                if (motivo == null)
                {
                    return;
                }

                if (string.IsNullOrWhiteSpace(motivo))
                {
                    await DisplayAlertAsync(
                        "Error",
                        "Debe ingresar un motivo para reabrir la caja.",
                        "OK");
                    return;
                }

                floricola.ReabrirCaja(cajaId, motivo);
                CargarDatos();

                await DisplayAlertAsync(
                    "Éxito",
                    "Caja reabierta correctamente.",
                    "OK");
            }
            catch (Exception ex)
            {
                await DisplayAlertAsync(
                    "Error",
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

    public class BoncheVista
    {
        public int Id { get; set; }
        public string VariedadNombre { get; set; } = "";
        public string Bloque { get; set; } = "";
        public string Cosechador { get; set; } = "";
        public int Tallos { get; set; }
        public int LongitudCm { get; set; }
        public string EstadoBonche { get; set; } = "";
        public string CausaRechazo { get; set; } = "";
    }
}
