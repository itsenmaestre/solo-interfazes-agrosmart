using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Gui
{
    public partial class CrearTareasPage : Page
    {
        private List<DetalleInsumoDTO> _insumosDetalle;
        private List<TareaLocalDTO> _tareasOriginales;
        private bool _modoEdicion = false;
        private TareaLocalDTO _tareaEditando;

        public CrearTareasPage()
        {
            InitializeComponent();
            _insumosDetalle = new List<DetalleInsumoDTO>();
            _tareasOriginales = new List<TareaLocalDTO>();

            Loaded += CrearTareasPage_Loaded;
        }

        private void CrearTareasPage_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                InicializarFormulario();
                CargarDatosEjemplo();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Error al cargar la página: {ex.Message}",
                    "Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error
                );
            }
        }

        #region Inicialización

        private void InicializarFormulario()
        {
            // Configurar fecha mínima para el DatePicker (RB-45)
            dpFechaProgramada.DisplayDateStart = DateTime.Today;
            dpFechaProgramada.SelectedDate = DateTime.Today;

            // Configurar DataGrid de insumos
            dgInsumosDetalle.ItemsSource = _insumosDetalle;

            // Estado inicial
            LimpiarFormulario();
        }

        private void CargarDatosEjemplo()
        {
            // Datos de ejemplo para cultivos (RB-40)
            var cultivosEjemplo = new List<CultivoDTO>
            {
                new CultivoDTO { IdCultivo = 1, Nombre = "Tomate - Lote A" },
                new CultivoDTO { IdCultivo = 2, Nombre = "Lechuga - Invernadero 1" },
                new CultivoDTO { IdCultivo = 3, Nombre = "Maíz - Parcela Norte" },
                new CultivoDTO { IdCultivo = 4, Nombre = "Fresa - Zona Sur" }
            };

            cmbCultivo.ItemsSource = cultivosEjemplo;

            // Cargar filtro de cultivos
            cmbFiltroCultivo.Items.Clear();
            cmbFiltroCultivo.Items.Add(new ComboBoxItem { Content = "Todos los cultivos", IsSelected = true });
            foreach (var cultivo in cultivosEjemplo)
            {
                cmbFiltroCultivo.Items.Add(new ComboBoxItem { Content = cultivo.Nombre, Tag = cultivo.IdCultivo });
            }

            // Datos de ejemplo para insumos (RB-60, RB-61)
            var insumosEjemplo = new List<InsumoDTO>
            {
                new InsumoDTO { IdInsumo = 1, Nombre = "Fertilizante NPK", Tipo = "CONSUMIBLE", StockDisponible = 50 },
                new InsumoDTO { IdInsumo = 2, Nombre = "Pesticida Orgánico", Tipo = "CONSUMIBLE", StockDisponible = 30 },
                new InsumoDTO { IdInsumo = 3, Nombre = "Pala", Tipo = "HERRAMIENTA", StockDisponible = 5 },
                new InsumoDTO { IdInsumo = 4, Nombre = "Rastrillo", Tipo = "HERRAMIENTA", StockDisponible = 8 },
                new InsumoDTO { IdInsumo = 5, Nombre = "Manguera de riego", Tipo = "HERRAMIENTA", StockDisponible = 3 }
            };

            cmbInsumo.ItemsSource = insumosEjemplo;

            // Datos de ejemplo para tareas (RB-41)
            _tareasOriginales = new List<TareaLocalDTO>
            {
                new TareaLocalDTO
                {
                    IdTarea = 1,
                    Titulo = "Riego matutino",
                    CultivoNombre = "Tomate - Lote A",
                    FechaProgramada = DateTime.Today,
                    Prioridad = "ALTA",
                    Estado = "PENDIENTE",
                    EsRecurrente = true,
                    EsRecurrenteTexto = "🔄 Sí",
                    EstadoBrush = new SolidColorBrush(Color.FromRgb(241, 196, 15))
                },
                new TareaLocalDTO
                {
                    IdTarea = 2,
                    Titulo = "Aplicación de fertilizante",
                    CultivoNombre = "Lechuga - Invernadero 1",
                    FechaProgramada = DateTime.Today.AddDays(1),
                    Prioridad = "MEDIA",
                    Estado = "PENDIENTE",
                    EsRecurrente = false,
                    EsRecurrenteTexto = "❌ No",
                    EstadoBrush = new SolidColorBrush(Color.FromRgb(241, 196, 15))
                },
                new TareaLocalDTO
                {
                    IdTarea = 3,
                    Titulo = "Control de plagas",
                    CultivoNombre = "Fresa - Zona Sur",
                    FechaProgramada = DateTime.Today.AddDays(2),
                    Prioridad = "URGENTE",
                    Estado = "EN_PROGRESO",
                    EsRecurrente = false,
                    EsRecurrenteTexto = "❌ No",
                    EstadoBrush = new SolidColorBrush(Color.FromRgb(52, 152, 219))
                },
                new TareaLocalDTO
                {
                    IdTarea = 4,
                    Titulo = "Cosecha de hortalizas",
                    CultivoNombre = "Lechuga - Invernadero 1",
                    FechaProgramada = DateTime.Today.AddDays(-3),
                    Prioridad = "ALTA",
                    Estado = "COMPLETADA",
                    EsRecurrente = false,
                    EsRecurrenteTexto = "❌ No",
                    EstadoBrush = new SolidColorBrush(Color.FromRgb(46, 204, 113))
                },
                new TareaLocalDTO
                {
                    IdTarea = 5,
                    Titulo = "Poda de ramas",
                    CultivoNombre = "Tomate - Lote A",
                    FechaProgramada = DateTime.Today.AddDays(5),
                    Prioridad = "BAJA",
                    Estado = "PENDIENTE",
                    EsRecurrente = true,
                    EsRecurrenteTexto = "🔄 Sí",
                    EstadoBrush = new SolidColorBrush(Color.FromRgb(241, 196, 15))
                }
            };

            dgTareas.ItemsSource = _tareasOriginales;
        }

        #endregion

        #region Gestión de Insumos (DETALLE_TAREA)

        private void BtnAgregarInsumo_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Validar selección de insumo (RB-60)
                if (cmbInsumo.SelectedItem == null)
                {
                    MessageBox.Show("Debe seleccionar un insumo.", "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var insumo = cmbInsumo.SelectedItem as InsumoDTO;

                // Validar cantidad para consumibles (RB-61)
                if (!decimal.TryParse(txtCantidadInsumo.Text, out decimal cantidad) || cantidad <= 0)
                {
                    if (insumo.Tipo == "CONSUMIBLE")
                    {
                        MessageBox.Show("La cantidad debe ser mayor que 0 para insumos consumibles.", "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                    cantidad = 1; // Para herramientas, cantidad por defecto es 1
                }

                // Validar que no se exceda el stock disponible
                if (cantidad > insumo.StockDisponible)
                {
                    MessageBox.Show(
                        $"La cantidad solicitada ({cantidad}) excede el stock disponible ({insumo.StockDisponible}).",
                        "Stock Insuficiente",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning
                    );
                    return;
                }

                // Verificar si ya está agregado
                if (_insumosDetalle.Any(i => i.IdInsumo == insumo.IdInsumo))
                {
                    MessageBox.Show("Este insumo ya ha sido agregado.", "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Agregar a la lista
                _insumosDetalle.Add(new DetalleInsumoDTO
                {
                    IdInsumo = insumo.IdInsumo,
                    NombreInsumo = insumo.Nombre,
                    TipoInsumo = insumo.Tipo,
                    CantidadUsada = cantidad,
                    StockDisponible = insumo.StockDisponible
                });

                // Refrescar DataGrid
                dgInsumosDetalle.Items.Refresh();

                // Limpiar selección
                cmbInsumo.SelectedIndex = -1;
                txtCantidadInsumo.Text = "0";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al agregar insumo: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnQuitarInsumo_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var button = sender as Button;
                var detalle = button?.Tag as DetalleInsumoDTO;

                if (detalle != null)
                {
                    _insumosDetalle.Remove(detalle);
                    dgInsumosDetalle.Items.Refresh();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al quitar insumo: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        #endregion

        #region Eventos de Recurrencia

        private void ChkEsRecurrente_Checked(object sender, RoutedEventArgs e)
        {
            pnlRecurrencia.Visibility = Visibility.Visible;
        }

        private void ChkEsRecurrente_Unchecked(object sender, RoutedEventArgs e)
        {
            pnlRecurrencia.Visibility = Visibility.Collapsed;
            txtFrecuenciaDias.Text = "7";
        }

        #endregion

        #region Guardar y Limpiar

        private void BtnGuardar_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Validaciones básicas
                if (string.IsNullOrWhiteSpace(txtTitulo.Text))
                {
                    MessageBox.Show("El título es obligatorio.", "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (cmbCultivo.SelectedItem == null)
                {
                    MessageBox.Show("Debe seleccionar un cultivo (RB-40).", "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtDescripcion.Text))
                {
                    MessageBox.Show("La descripción es obligatoria.", "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (!dpFechaProgramada.SelectedDate.HasValue)
                {
                    MessageBox.Show("Debe seleccionar una fecha programada.", "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Validar fecha no sea anterior a hoy (RB-45)
                if (dpFechaProgramada.SelectedDate.Value < DateTime.Today)
                {
                    MessageBox.Show("La fecha programada no puede ser anterior a hoy (RB-45).", "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Validar recurrencia (RB-43)
                if (chkEsRecurrente.IsChecked == true)
                {
                    if (!int.TryParse(txtFrecuenciaDias.Text, out int frecuencia) || frecuencia <= 0)
                    {
                        MessageBox.Show("La frecuencia debe ser mayor que 0 (RB-43).", "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                }

                // Aquí se guardaría en la base de datos
                // Por ahora solo mostramos mensaje de éxito

                string accion = _modoEdicion ? "actualizada" : "creada";
                MessageBox.Show(
                    $"Tarea {accion} exitosamente.\n\n" +
                    $"Título: {txtTitulo.Text}\n" +
                    $"Cultivo: {(cmbCultivo.SelectedItem as CultivoDTO)?.Nombre}\n" +
                    $"Fecha: {dpFechaProgramada.SelectedDate.Value:dd/MM/yyyy}\n" +
                    $"Estado: {(cmbEstado.SelectedItem as ComboBoxItem)?.Content}\n" +
                    $"Insumos agregados: {_insumosDetalle.Count}",
                    "Éxito",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information
                );

                // Agregar tarea de ejemplo al DataGrid
                if (!_modoEdicion)
                {
                    var nuevaTarea = new TareaLocalDTO
                    {
                        IdTarea = _tareasOriginales.Count + 1,
                        Titulo = txtTitulo.Text,
                        CultivoNombre = (cmbCultivo.SelectedItem as CultivoDTO)?.Nombre,
                        FechaProgramada = dpFechaProgramada.SelectedDate.Value,
                        Prioridad = (cmbPrioridad.SelectedItem as ComboBoxItem)?.Content.ToString(),
                        Estado = (cmbEstado.SelectedItem as ComboBoxItem)?.Content.ToString(),
                        EsRecurrente = chkEsRecurrente.IsChecked == true,
                        EsRecurrenteTexto = chkEsRecurrente.IsChecked == true ? "🔄 Sí" : "❌ No",
                        EstadoBrush = ObtenerColorEstado((cmbEstado.SelectedItem as ComboBoxItem)?.Content.ToString())
                    };

                    _tareasOriginales.Add(nuevaTarea);
                    dgTareas.Items.Refresh();
                }

                LimpiarFormulario();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnLimpiar_Click(object sender, RoutedEventArgs e)
        {
            LimpiarFormulario();
        }

        private void LimpiarFormulario()
        {
            txtTitulo.Clear();
            cmbCultivo.SelectedIndex = -1;
            txtDescripcion.Clear();
            cmbInsumo.SelectedIndex = -1;
            txtCantidadInsumo.Text = "0";
            dpFechaProgramada.SelectedDate = DateTime.Today;
            cmbPrioridad.SelectedIndex = 1; // MEDIA
            cmbEstado.SelectedIndex = 0; // PENDIENTE
            chkEsRecurrente.IsChecked = false;
            txtFrecuenciaDias.Text = "7";
            txtNotas.Clear();

            _insumosDetalle.Clear();
            dgInsumosDetalle.Items.Refresh();

            _modoEdicion = false;
            _tareaEditando = null;
            btnGuardar.Content = "💾 Crear Tarea";
        }

        #endregion

        #region Búsqueda y Filtrado

        private void TxtBuscar_TextChanged(object sender, TextChangedEventArgs e)
        {
            AplicarFiltros();
        }

        private void TxtBuscar_GotFocus(object sender, RoutedEventArgs e)
        {
            txtBuscarPlaceholder.Visibility = Visibility.Collapsed;
        }

        private void TxtBuscar_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBuscar.Text))
            {
                txtBuscarPlaceholder.Visibility = Visibility.Visible;
            }
        }

        private void CmbFiltro_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (IsLoaded)
            {
                AplicarFiltros();
            }
        }

        private void AplicarFiltros()
        {
            try
            {
                var tareasFiltradas = _tareasOriginales.AsEnumerable();

                // Filtro de búsqueda
                string busqueda = txtBuscar.Text.ToLower();
                if (!string.IsNullOrWhiteSpace(busqueda))
                {
                    tareasFiltradas = tareasFiltradas.Where(t =>
                        t.Titulo.ToLower().Contains(busqueda) ||
                        t.CultivoNombre.ToLower().Contains(busqueda)
                    );
                }

                // Filtro de cultivo
                var itemCultivo = cmbFiltroCultivo.SelectedItem as ComboBoxItem;
                if (itemCultivo != null && itemCultivo.Tag != null)
                {
                    string cultivoNombre = itemCultivo.Content.ToString();
                    tareasFiltradas = tareasFiltradas.Where(t => t.CultivoNombre == cultivoNombre);
                }

                // Filtro de estado
                var itemEstado = cmbFiltroEstado.SelectedItem as ComboBoxItem;
                string filtroEstado = itemEstado?.Content.ToString();
                if (filtroEstado != null && filtroEstado != "Todos los estados")
                {
                    tareasFiltradas = tareasFiltradas.Where(t => t.Estado == filtroEstado);
                }

                dgTareas.ItemsSource = tareasFiltradas.ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al filtrar: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        #endregion

        #region Acciones del DataGrid

        private void BtnVer_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var button = sender as Button;
                var tarea = button?.Tag as TareaLocalDTO;

                if (tarea != null)
                {
                    string mensaje = $"DETALLES DE LA TAREA\n\n" +
                                   $"ID: {tarea.IdTarea}\n" +
                                   $"Título: {tarea.Titulo}\n" +
                                   $"Cultivo: {tarea.CultivoNombre}\n" +
                                   $"Fecha Programada: {tarea.FechaProgramada:dd/MM/yyyy}\n" +
                                   $"Prioridad: {tarea.Prioridad}\n" +
                                   $"Estado: {tarea.Estado}\n" +
                                   $"Recurrente: {(tarea.EsRecurrente ? "Sí" : "No")}";

                    MessageBox.Show(mensaje, "Detalles de Tarea", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al ver detalles: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnEditar_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var button = sender as Button;
                var tarea = button?.Tag as TareaLocalDTO;

                if (tarea != null)
                {
                    _modoEdicion = true;
                    _tareaEditando = tarea;

                    // Cargar datos en el formulario
                    txtTitulo.Text = tarea.Titulo;
                    dpFechaProgramada.SelectedDate = tarea.FechaProgramada;

                    // Seleccionar prioridad
                    foreach (ComboBoxItem item in cmbPrioridad.Items)
                    {
                        if (item.Content.ToString() == tarea.Prioridad)
                        {
                            cmbPrioridad.SelectedItem = item;
                            break;
                        }
                    }

                    // Seleccionar estado
                    foreach (ComboBoxItem item in cmbEstado.Items)
                    {
                        if (item.Content.ToString() == tarea.Estado)
                        {
                            cmbEstado.SelectedItem = item;
                            break;
                        }
                    }

                    chkEsRecurrente.IsChecked = tarea.EsRecurrente;

                    btnGuardar.Content = "💾 Actualizar Tarea";

                    MessageBox.Show(
                        "Datos cargados para edición. Modifique los campos necesarios y presione 'Actualizar Tarea'.",
                        "Modo Edición",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al editar: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnCancelar_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var button = sender as Button;
                var tarea = button?.Tag as TareaLocalDTO;

                if (tarea != null)
                {
                    var result = MessageBox.Show(
                        $"¿Está seguro de cancelar la tarea '{tarea.Titulo}'?",
                        "Confirmar Cancelación",
                        MessageBoxButton.YesNo,
                        MessageBoxImage.Warning
                    );

                    if (result == MessageBoxResult.Yes)
                    {
                        tarea.Estado = "CANCELADA";
                        tarea.EstadoBrush = ObtenerColorEstado("CANCELADA");
                        dgTareas.Items.Refresh();

                        MessageBox.Show("Tarea cancelada exitosamente.", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cancelar: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        #endregion

        #region Métodos Auxiliares

        private SolidColorBrush ObtenerColorEstado(string estado)
        {
            switch (estado)
            {
                case "PENDIENTE":
                    return new SolidColorBrush(Color.FromRgb(241, 196, 15)); // Amarillo

                case "EN_PROGRESO":
                    return new SolidColorBrush(Color.FromRgb(52, 152, 219)); // Azul

                case "COMPLETADA":
                    return new SolidColorBrush(Color.FromRgb(46, 204, 113)); // Verde

                case "CANCELADA":
                    return new SolidColorBrush(Color.FromRgb(231, 76, 60)); // Rojo

                default:
                    return new SolidColorBrush(Color.FromRgb(149, 165, 166)); // Gris
            }
        }


        #endregion
    }

    #region DTOs

    public class CultivoDTO
    {
        public int IdCultivo { get; set; }
        public string Nombre { get; set; }
    }

    public class InsumoDTO
    {
        public int IdInsumo { get; set; }
        public string Nombre { get; set; }
        public string Tipo { get; set; }
        public decimal StockDisponible { get; set; }
    }

    public class DetalleInsumoDTO
    {
        public int IdInsumo { get; set; }
        public string NombreInsumo { get; set; }
        public string TipoInsumo { get; set; }
        public decimal CantidadUsada { get; set; }
        public decimal StockDisponible { get; set; }
    }

    public class TareaLocalDTO
    {
        public int IdTarea { get; set; }
        public string Titulo { get; set; }
        public string CultivoNombre { get; set; }
        public DateTime FechaProgramada { get; set; }
        public string Prioridad { get; set; }
        public string Estado { get; set; }
        public bool EsRecurrente { get; set; }
        public string EsRecurrenteTexto { get; set; }
        public SolidColorBrush EstadoBrush { get; set; }
    }

    #endregion
}