
using System;
using RamirezPabloFloricolaMAUI.Clase;
using RamirezPabloFloricolaMAUI.Data;

namespace RamirezPabloFloricolaMAUI
{
    public partial class VariedadesPage : ContentPage
    {
        Floricola floricola;

        public VariedadesPage()
        {
            InitializeComponent();

            floricola = new Floricola("floricola.db");
            floricola.CrearTablas();

            CargarVariedades();
        }

        private void CargarVariedades()
        {
            VariedadesCollectionView.ItemsSource =
                floricola.LeerVariedades();
        }

        private bool ValidarCampos()
        {
            if (string.IsNullOrWhiteSpace(NombreEntry.Text) ||
                string.IsNullOrWhiteSpace(ColorEntry.Text))
            {
                return false;
            }

            if (!int.TryParse(MinimoEntry.Text, out int minimo) ||
                !int.TryParse(MaximoEntry.Text, out int maximo))
            {
                return false;
            }

            if (minimo <= 0 || maximo < minimo)
            {
                return false;
            }

            return true;
        }

        private void LimpiarCampos()
        {
            VariedadesCollectionView.SelectedItem = null;

            IdEntry.Text = "";
            NombreEntry.Text = "";
            ColorEntry.Text = "";
            MinimoEntry.Text = "";
            MaximoEntry.Text = "";
        }

        private async void cmdCrear_Clicked(object? sender, EventArgs e)
        {
            try
            {
                if (!ValidarCampos())
                {
                    await DisplayAlertAsync(
                        "Error",
                        "Ingrese nombre, color y longitudes válidas. La longitud mínima debe ser mayor que cero y no superar la máxima.",
                        "OK");
                    return;
                }

                Variedad variedad = new Variedad
                {
                    Nombre = NombreEntry.Text!.Trim(),
                    Color = ColorEntry.Text!.Trim(),
                    LongitudMinCm = int.Parse(MinimoEntry.Text!),
                    LongitudMaxCm = int.Parse(MaximoEntry.Text!)
                };

                floricola.InsertarVariedad(variedad);

                LimpiarCampos();
                CargarVariedades();

                await DisplayAlertAsync(
                    "Información",
                    "Variedad registrada correctamente.",
                    "OK");
            }
            catch (Exception ex)
            {
                await DisplayAlertAsync(
                    "Error",
                    "No se pudo insertar: " + ex.Message,
                    "OK");
            }
        }

        private async void cmdLeer_Clicked(object? sender, EventArgs e)
        {
            try
            {
                CargarVariedades();

                await DisplayAlertAsync(
                    "Información",
                    "Variedades cargadas correctamente.",
                    "OK");
            }
            catch (Exception ex)
            {
                await DisplayAlertAsync(
                    "Error",
                    "No se pudo consultar: " + ex.Message,
                    "OK");
            }
        }

        private async void cmdActualizar_Clicked(object? sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(IdEntry.Text, out int id))
                {
                    await DisplayAlertAsync(
                        "Error",
                        "Seleccione una variedad de la lista.",
                        "OK");
                    return;
                }

                if (!ValidarCampos())
                {
                    await DisplayAlertAsync(
                        "Error",
                        "Ingrese nombre, color y longitudes válidas. La longitud mínima debe ser mayor que cero y no superar la máxima.",
                        "OK");
                    return;
                }

                Variedad variedad = new Variedad
                {
                    Id = id,
                    Nombre = NombreEntry.Text!.Trim(),
                    Color = ColorEntry.Text!.Trim(),
                    LongitudMinCm = int.Parse(MinimoEntry.Text!),
                    LongitudMaxCm = int.Parse(MaximoEntry.Text!)
                };

                bool actualizado = floricola.ActualizarVariedad(variedad);

                if (actualizado)
                {
                    CargarVariedades();

                    await DisplayAlertAsync(
                        "Éxito",
                        "Variedad actualizada correctamente.",
                        "OK");
                }
                else
                {
                    await DisplayAlertAsync(
                        "Información",
                        "Variedad no encontrada.",
                        "OK");
                }
            }
            catch (Exception ex)
            {
                await DisplayAlertAsync(
                    "Error",
                    "No se pudo actualizar: " + ex.Message,
                    "OK");
            }
        }

        private async void cmdBorrar_Clicked(object? sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(IdEntry.Text, out int id))
                {
                    await DisplayAlertAsync(
                        "Error",
                        "Seleccione una variedad de la lista.",
                        "OK");
                    return;
                }

                bool confirmar = await DisplayAlertAsync(
                    "Confirmar eliminación",
                    "¿Está seguro de eliminar esta variedad?",
                    "Sí, eliminar",
                    "Cancelar");

                if (!confirmar)
                {
                    return;
                }

                bool eliminado = floricola.EliminarVariedad(id);

                if (eliminado)
                {
                    LimpiarCampos();
                    CargarVariedades();

                    await DisplayAlertAsync(
                        "Éxito",
                        "Variedad eliminada correctamente.",
                        "OK");
                }
                else
                {
                    await DisplayAlertAsync(
                        "Información",
                        "Variedad no encontrada.",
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

        private void cmdLimpiar_Clicked(object? sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void VariedadesCollectionView_SelectionChanged(
            object? sender, SelectionChangedEventArgs e)
        {
            if (e.CurrentSelection.Count > 0)
            {
                Variedad? variedad =
                    e.CurrentSelection[0] as Variedad;

                if (variedad != null)
                {
                    IdEntry.Text = variedad.Id.ToString();
                    NombreEntry.Text = variedad.Nombre;
                    ColorEntry.Text = variedad.Color;
                    MinimoEntry.Text =
                        variedad.LongitudMinCm.ToString();
                    MaximoEntry.Text =
                        variedad.LongitudMaxCm.ToString();
                }
            }
        }

        private async void cmdVolver_Clicked(object? sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }
    }
}
