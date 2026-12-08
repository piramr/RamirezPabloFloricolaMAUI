
using System;
using RamirezPabloFloricolaMAUI.Clase;
using RamirezPabloFloricolaMAUI.Data;

namespace RamirezPabloFloricolaMAUI
{
    public partial class BonchePage : ContentPage
    {
        Floricola floricola;
        int cajaId;
        int boncheId;
        bool cajaCerrada;

        public BonchePage(int idCaja)
        {
            InitializeComponent();

            cajaId = idCaja;
            boncheId = 0;

            floricola = new Floricola("floricola.db");
            floricola.CrearTablas();

            CargarDatos();
        }

        public BonchePage(int idCaja, int idBonche)
        {
            InitializeComponent();

            cajaId = idCaja;
            boncheId = idBonche;

            floricola = new Floricola("floricola.db");
            floricola.CrearTablas();

            CargarDatos();
        }

        private void CargarDatos()
        {
            Caja? caja = floricola.LeerCajaPorId(cajaId);

            if (caja == null)
            {
                throw new Exception("La caja no existe.");
            }

            cajaCerrada = caja.Estado == "Cerrada";

            CajaLabel.Text = "Caja: " + caja.CodigoEtiqueta +
                " | Tipo: " + caja.TipoCaja;

            VariedadPicker.ItemsSource = floricola.LeerVariedades();

            if (boncheId > 0)
            {
                TituloLabel.Text = "DETALLE DEL BONCHE";
                cmdGuardar.Text = "Actualizar bonche";
                cmdEliminar.IsVisible = true;

                CargarBonche();
            }
            else
            {
                TituloLabel.Text = "REGISTRAR BONCHE";
                cmdGuardar.Text = "Guardar bonche";
                cmdEliminar.IsVisible = false;
            }

            BloquearCampos();
        }

        private void CargarBonche()
        {
            Bonche? bonche = floricola.LeerBonchePorId(boncheId);

            if (bonche == null || bonche.CajaId != cajaId)
            {
                throw new Exception("El bonche no existe en esta caja.");
            }

            IdEntry.Text = bonche.Id.ToString();

            BloqueEntry.Text = bonche.Bloque;
            CosechadorEntry.Text = bonche.Cosechador;
            LongitudEntry.Text = bonche.LongitudCm.ToString();
            TallosEntry.Text = bonche.Tallos.ToString();

            RechazadoCheckBox.IsChecked = bonche.Rechazado;
            CausaEditor.Text = bonche.CausaRechazo;

            foreach (Variedad variedad in
                     floricola.LeerVariedades())
            {
                if (variedad.Id == bonche.VariedadId)
                {
                    VariedadPicker.SelectedItem =
                        BuscarVariedadEnPicker(variedad.Id);
                    break;
                }
            }
        }

        private Variedad? BuscarVariedadEnPicker(int id)
        {
            if (VariedadPicker.ItemsSource == null)
            {
                return null;
            }

            foreach (object item in VariedadPicker.ItemsSource)
            {
                if (item is Variedad variedad &&
                    variedad.Id == id)
                {
                    return variedad;
                }
            }

            return null;
        }

        private void BloquearCampos()
        {
            VariedadPicker.IsEnabled = !cajaCerrada;
            BloqueEntry.IsEnabled = !cajaCerrada;
            CosechadorEntry.IsEnabled = !cajaCerrada;
            LongitudEntry.IsEnabled = !cajaCerrada;
            RechazadoCheckBox.IsEnabled = !cajaCerrada;
            CausaEditor.IsEnabled = !cajaCerrada;

            cmdGuardar.IsVisible = !cajaCerrada;

            cmdEliminar.IsVisible =
                !cajaCerrada && boncheId > 0;

            if (cajaCerrada)
            {
                TituloLabel.Text = "CONSULTAR BONCHE";
            }
        }

        private void VariedadPicker_SelectedIndexChanged(
            object? sender, EventArgs e)
        {
            Variedad? variedad =
                VariedadPicker.SelectedItem as Variedad;

            if (variedad != null)
            {
                RangoLabel.Text =
                    "Longitud permitida: " +
                    variedad.LongitudMinCm +
                    " a " +
                    variedad.LongitudMaxCm + " cm";
            }
            else
            {
                RangoLabel.Text =
                    "Seleccione una variedad para ver su rango.";
            }
        }

        private void LongitudEntry_TextChanged(
            object? sender, TextChangedEventArgs e)
        {
            if (int.TryParse(LongitudEntry.Text, out int longitud)
                && longitud > 0)
            {
                if (longitud >= 80)
                {
                    TallosEntry.Text = "20";
                }
                else
                {
                    TallosEntry.Text = "25";
                }
            }
            else
            {
                TallosEntry.Text = "";
            }
        }

        private void RechazadoCheckBox_CheckedChanged(
            object? sender, CheckedChangedEventArgs e)
        {
            CausaLayout.IsVisible = e.Value;

            if (!e.Value)
            {
                CausaEditor.Text = "";
            }
        }

        private async void cmdGuardar_Clicked(
            object? sender, EventArgs e)
        {
            try
            {
                Caja? caja = floricola.LeerCajaPorId(cajaId);

                if (caja == null || caja.Estado == "Cerrada")
                {
                    await DisplayAlertAsync(
                        "Error",
                        "La caja está cerrada o no existe.",
                        "OK");
                    return;
                }

                Variedad? variedad =
                    VariedadPicker.SelectedItem as Variedad;

                if (variedad == null)
                {
                    await DisplayAlertAsync(
                        "Error",
                        "Seleccione una variedad de rosa.",
                        "OK");
                    return;
                }

                if (string.IsNullOrWhiteSpace(BloqueEntry.Text))
                {
                    await DisplayAlertAsync(
                        "Error",
                        "Ingrese el bloque de cosecha.",
                        "OK");
                    return;
                }

                if (string.IsNullOrWhiteSpace(CosechadorEntry.Text))
                {
                    await DisplayAlertAsync(
                        "Error",
                        "Ingrese el nombre del cosechador.",
                        "OK");
                    return;
                }

                if (!int.TryParse(
                    LongitudEntry.Text, out int longitud)
                    || longitud <= 0)
                {
                    await DisplayAlertAsync(
                        "Error",
                        "Ingrese una longitud válida.",
                        "OK");
                    return;
                }

                if (longitud < variedad.LongitudMinCm ||
                    longitud > variedad.LongitudMaxCm)
                {
                    await DisplayAlertAsync(
                        "Error",
                        "La longitud debe estar entre " +
                        variedad.LongitudMinCm + " y " +
                        variedad.LongitudMaxCm + " cm.",
                        "OK");
                    return;
                }

                if (RechazadoCheckBox.IsChecked &&
                    string.IsNullOrWhiteSpace(CausaEditor.Text))
                {
                    await DisplayAlertAsync(
                        "Error",
                        "Debe indicar la causa del rechazo.",
                        "OK");
                    return;
                }

                int tallos;

                if (longitud >= 80)
                {
                    tallos = 20;
                }
                else
                {
                    tallos = 25;
                }

                Bonche bonche = new Bonche
                {
                    Id = boncheId,
                    CajaId = cajaId,
                    VariedadId = variedad.Id,
                    Bloque = BloqueEntry.Text.Trim(),
                    Cosechador = CosechadorEntry.Text.Trim(),
                    LongitudCm = longitud,
                    Tallos = tallos,
                    Rechazado = RechazadoCheckBox.IsChecked,
                    CausaRechazo = RechazadoCheckBox.IsChecked
                        ? CausaEditor.Text?.Trim() ?? ""
                        : ""
                };

                if (boncheId == 0)
                {
                    floricola.InsertarBonche(bonche);

                    await DisplayAlertAsync(
                        "Éxito",
                        "Bonche registrado correctamente.",
                        "OK");
                }
                else
                {
                    floricola.ActualizarBonche(bonche);

                    await DisplayAlertAsync(
                        "Éxito",
                        "Bonche actualizado correctamente.",
                        "OK");
                }

                await Navigation.PopAsync();
            }
            catch (Exception ex)
            {
                await DisplayAlertAsync(
                    "Error",
                    "No se pudo guardar el bonche: " +
                    ex.Message,
                    "OK");
            }
        }

        private async void cmdEliminar_Clicked(
            object? sender, EventArgs e)
        {
            try
            {
                if (boncheId == 0)
                {
                    return;
                }

                Caja? caja = floricola.LeerCajaPorId(cajaId);

                if (caja == null || caja.Estado == "Cerrada")
                {
                    await DisplayAlertAsync(
                        "Error",
                        "No se puede eliminar un bonche de una caja cerrada.",
                        "OK");
                    return;
                }

                bool confirmar = await DisplayAlertAsync(
                    "Eliminar bonche",
                    "¿Está seguro de eliminar este bonche?",
                    "Sí, eliminar",
                    "Cancelar");

                if (!confirmar)
                {
                    return;
                }

                bool eliminado =
                    floricola.EliminarBonche(boncheId);

                if (eliminado)
                {
                    await DisplayAlertAsync(
                        "Éxito",
                        "Bonche eliminado correctamente.",
                        "OK");

                    await Navigation.PopAsync();
                }
                else
                {
                    await DisplayAlertAsync(
                        "Información",
                        "No se encontró el bonche.",
                        "OK");
                }
            }
            catch (Exception ex)
            {
                await DisplayAlertAsync(
                    "Error",
                    "No se pudo eliminar: " + ex.Message,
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
