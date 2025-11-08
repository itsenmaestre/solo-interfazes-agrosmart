using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Gui
{
    public partial class SuministrosPage : Page
    {
        private ObservableCollection<Insumo> insumos;
        private ObservableCollection<Insumo> insumosFiltrados;
        private Insumo insumoEnEdicion = null;

        public SuministrosPage()
        {
            InitializeComponent();
            insumos = new ObservableCollection<Insumo>();
            insumosFiltrados = new ObservableCollection<Insumo>();
            dgInsumos.ItemsSource = insumosFiltrados;

            // Datos de ejemplo para demostración
            CargarDatosEjemplo();
        }

        private void CargarDatosEjemplo()
        {
            insumos.Add(new Insumo
            {
                Id = 1,
                Nombre = "Fertilizante NPK 15-15-15",
                Tipo = "CONSUMIBLE",
                UnidadMedida = "kg",
                StockActual = 150,
                StockMinimo = 50,
                CostoUnitario = 2500,
                Descripcion = "Fertilizante completo para cultivos"
            });

            insumos.Add(new Insumo
            {
                Id = 2,
                Nombre = "Herbicida Glifosato",
                Tipo = "CONSUMIBLE",
                UnidadMedida = "litros",
                StockActual = 25,
                StockMinimo = 30,
                CostoUnitario = 18000,
                Descripcion = "Control de malezas de hoja ancha"
            });

            insumos.Add(new Insumo
            {
                Id = 3,
                Nombre = "Tractor John Deere 5075E",
                Tipo = "ACTIVO_FIJO",
                UnidadMedida = "unidades",
                StockActual = 1,
                StockMinimo = 1,
                CostoUnitario = 85000000,
                Descripcion = "Tractor para labores agrícolas"
            });

            insumos.Add(new Insumo
            {
                Id = 4,
                Nombre = "Semilla de Maíz Híbrido",
                Tipo = "CONSUMIBLE",
                UnidadMedida = "kg",
                StockActual = 8,
                StockMinimo = 20,
                CostoUnitario = 45000,
                Descripcion = "Semilla certificada de alto rendimiento"
            });

            ActualizarLista();
        }

        private void BtnGuardar_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // RB-30: Solo ADMINISTRADOR puede registrar/editar INSUMO
                // RB-13: Validar campos obligatorios
                if (string.IsNullOrWhiteSpace(txtNombre.Text))
                {
                    MessageBox.Show("El nombre del insumo es obligatorio.",
                        "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // RB-32: STOCK_ACTUAL, STOCK_MINIMO, COSTO_UNITARIO ≥ 0
                if (!decimal.TryParse(txtStockActual.Text, out decimal stockActual) || stockActual < 0)
                {
                    MessageBox.Show("El stock actual debe ser un número mayor o igual a 0.",
                        "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (!decimal.TryParse(txtStockMinimo.Text, out decimal stockMinimo) || stockMinimo < 0)
                {
                    MessageBox.Show("El stock mínimo debe ser un número mayor o igual a 0.",
                        "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (!decimal.TryParse(txtCostoUnitario.Text, out decimal costoUnitario) || costoUnitario < 0)
                {
                    MessageBox.Show("El costo unitario debe ser un número mayor o igual a 0.",
                        "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // RB-31: TIPO ∈ {CONSUMIBLE, ACTIVO_FIJO}
                string tipo = (cmbTipo.SelectedItem as ComboBoxItem)?.Content.ToString();
                if (string.IsNullOrEmpty(tipo))
                {
                    MessageBox.Show("Debe seleccionar un tipo de insumo.",
                        "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                string unidadMedida = (cmbUnidadMedida.SelectedItem as ComboBoxItem)?.Content.ToString();

                if (insumoEnEdicion == null)
                {
                    // Crear nuevo insumo
                    var nuevoInsumo = new Insumo
                    {
                        Id = insumos.Count > 0 ? insumos.Max(i => i.Id) + 1 : 1,
                        Nombre = txtNombre.Text.Trim(),
                        Tipo = tipo,
                        UnidadMedida = unidadMedida,
                        StockActual = stockActual,
                        StockMinimo = stockMinimo,
                        CostoUnitario = costoUnitario,
                        Descripcion = txtDescripcion.Text.Trim(),
                        FechaRegistro = DateTime.Now
                    };

                    insumos.Add(nuevoInsumo);

                    // RB-33: Alerta si stock actual < stock mínimo
                    if (nuevoInsumo.StockActual < nuevoInsumo.StockMinimo)
                    {
                        MessageBox.Show($"⚠️ ALERTA: El insumo '{nuevoInsumo.Nombre}' tiene stock bajo.\n\n" +
                            $"Stock actual: {nuevoInsumo.StockActual} {nuevoInsumo.UnidadMedida}\n" +
                            $"Stock mínimo: {nuevoInsumo.StockMinimo} {nuevoInsumo.UnidadMedida}\n\n" +
                            $"Se debe generar notificación a n8n (RB-33, RB-80).",
                            "Alerta de Stock", MessageBoxButton.OK, MessageBoxImage.Warning);
                    }

                    MessageBox.Show("✅ Insumo registrado exitosamente.",
                        "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    // Editar insumo existente
                    insumoEnEdicion.Nombre = txtNombre.Text.Trim();
                    insumoEnEdicion.Tipo = tipo;
                    insumoEnEdicion.UnidadMedida = unidadMedida;
                    insumoEnEdicion.StockActual = stockActual;
                    insumoEnEdicion.StockMinimo = stockMinimo;
                    insumoEnEdicion.CostoUnitario = costoUnitario;
                    insumoEnEdicion.Descripcion = txtDescripcion.Text.Trim();

                    // RB-33: Verificar alerta de stock
                    if (insumoEnEdicion.StockActual < insumoEnEdicion.StockMinimo)
                    {
                        MessageBox.Show($"⚠️ ALERTA: El insumo '{insumoEnEdicion.Nombre}' tiene stock bajo.\n\n" +
                            $"Stock actual: {insumoEnEdicion.StockActual} {insumoEnEdicion.UnidadMedida}\n" +
                            $"Stock mínimo: {insumoEnEdicion.StockMinimo} {insumoEnEdicion.UnidadMedida}\n\n" +
                            $"Se debe generar notificación a n8n (RB-33, RB-80).",
                            "Alerta de Stock", MessageBoxButton.OK, MessageBoxImage.Warning);
                    }

                    MessageBox.Show("✅ Insumo actualizado exitosamente.",
                        "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);

                    insumoEnEdicion = null;
                    btnGuardar.Content = "💾 Guardar Insumo";
                }

                LimpiarFormulario();
                ActualizarLista();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar el insumo: {ex.Message}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnEditar_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var insumo = button?.Tag as Insumo;

            if (insumo != null)
            {
                insumoEnEdicion = insumo;

                txtNombre.Text = insumo.Nombre;
                cmbTipo.SelectedIndex = insumo.Tipo == "CONSUMIBLE" ? 0 : 1;
                txtStockActual.Text = insumo.StockActual.ToString();
                txtStockMinimo.Text = insumo.StockMinimo.ToString();
                txtCostoUnitario.Text = insumo.CostoUnitario.ToString();
                txtDescripcion.Text = insumo.Descripcion;

                // Seleccionar unidad de medida
                foreach (ComboBoxItem item in cmbUnidadMedida.Items)
                {
                    if (item.Content.ToString() == insumo.UnidadMedida)
                    {
                        cmbUnidadMedida.SelectedItem = item;
                        break;
                    }
                }

                btnGuardar.Content = "💾 Actualizar Insumo";
                txtNombre.Focus();
            }
        }

        private void BtnEliminar_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var insumo = button?.Tag as Insumo;

            if (insumo != null)
            {
                // RB-93: Integridad referencial
                var resultado = MessageBox.Show(
                    $"¿Está seguro de eliminar el insumo '{insumo.Nombre}'?\n\n" +
                    $"NOTA: Según RB-93, debe verificar que no existan DETALLE_TAREA " +
                    $"asociados antes de eliminar. En producción use soft-delete.",
                    "Confirmar Eliminación",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (resultado == MessageBoxResult.Yes)
                {
                    insumos.Remove(insumo);
                    ActualizarLista();
                    MessageBox.Show("✅ Insumo eliminado exitosamente.",
                        "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
        }

        private void BtnLimpiar_Click(object sender, RoutedEventArgs e)
        {
            LimpiarFormulario();
        }

        private void LimpiarFormulario()
        {
            txtNombre.Clear();
            cmbTipo.SelectedIndex = 0;
            cmbUnidadMedida.SelectedIndex = 0;
            txtStockActual.Text = "0";
            txtStockMinimo.Text = "0";
            txtCostoUnitario.Text = "0";
            txtDescripcion.Clear();
            insumoEnEdicion = null;
            btnGuardar.Content = "💾 Guardar Insumo";
        }

        private void TxtBuscar_TextChanged(object sender, TextChangedEventArgs e)
        {
            // Ocultar/mostrar placeholder
            if (txtBuscarPlaceholder != null)
            {
                txtBuscarPlaceholder.Visibility = string.IsNullOrEmpty(txtBuscar.Text)
                    ? Visibility.Visible
                    : Visibility.Collapsed;
            }

            AplicarFiltros();
        }

        private void TxtBuscar_GotFocus(object sender, RoutedEventArgs e)
        {
            if (txtBuscarPlaceholder != null)
                txtBuscarPlaceholder.Visibility = Visibility.Collapsed;
        }

        private void TxtBuscar_LostFocus(object sender, RoutedEventArgs e)
        {
            if (txtBuscarPlaceholder != null && string.IsNullOrEmpty(txtBuscar.Text))
                txtBuscarPlaceholder.Visibility = Visibility.Visible;
        }

        private void CmbFiltroTipo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            AplicarFiltros();
        }

        private void AplicarFiltros()
        {
            if (insumos == null) return;

            var filtro = txtBuscar?.Text?.ToLower() ?? "";
            var tipoSeleccionado = (cmbFiltroTipo?.SelectedItem as ComboBoxItem)?.Content.ToString();

            var resultado = insumos.AsEnumerable();

            // Filtro por búsqueda
            if (!string.IsNullOrWhiteSpace(filtro))
            {
                resultado = resultado.Where(i =>
                    i.Nombre.ToLower().Contains(filtro) ||
                    i.Descripcion.ToLower().Contains(filtro));
            }

            // Filtro por tipo
            if (tipoSeleccionado != null && tipoSeleccionado != "Todos los tipos")
            {
                if (tipoSeleccionado == "⚠️ Stock Bajo")
                {
                    // RB-33: Mostrar insumos con stock bajo
                    resultado = resultado.Where(i => i.StockActual < i.StockMinimo);
                }
                else
                {
                    resultado = resultado.Where(i => i.Tipo == tipoSeleccionado);
                }
            }

            ActualizarLista(resultado.ToList());
        }

        private void ActualizarLista(List<Insumo> lista = null)
        {
            insumosFiltrados.Clear();
            var items = lista ?? insumos.ToList();

            foreach (var insumo in items)
            {
                insumosFiltrados.Add(insumo);
            }
        }
    }

    // Clase Insumo basada en las reglas de negocio
    public class Insumo
    {
        public int Id { get; set; }
        public string Nombre { get; set; }

        // RB-31: TIPO ∈ {CONSUMIBLE, ACTIVO_FIJO}
        public string Tipo { get; set; }

        public string UnidadMedida { get; set; }

        // RB-32: Deben ser ≥ 0
        public decimal StockActual { get; set; }
        public decimal StockMinimo { get; set; }
        public decimal CostoUnitario { get; set; }

        public string Descripcion { get; set; }
        public DateTime FechaRegistro { get; set; }

        // Propiedades calculadas para la UI
        public string EstadoTexto
        {
            get
            {
                // RB-33: Alerta cuando STOCK_ACTUAL < STOCK_MINIMO
                if (StockActual < StockMinimo)
                    return "BAJO";
                else if (StockActual <= StockMinimo * 1.5m)
                    return "MEDIO";
                else
                    return "OK";
            }
        }

        public string EstadoColor
        {
            get
            {
                if (StockActual < StockMinimo)
                    return "#E74C3C"; // Rojo - Alerta
                else if (StockActual <= StockMinimo * 1.5m)
                    return "#F39C12"; // Naranja - Precaución
                else
                    return "#4A7C59"; // Verde - OK
            }
        }

        public decimal ValorTotal => StockActual * CostoUnitario;
    }
}