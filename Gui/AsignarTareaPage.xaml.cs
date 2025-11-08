using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Gui
{
    public partial class AsignarEmpleadosPage : Page
    {
        private UsuarioDTO _empleadoSeleccionado;
        private List<AsignacionTareaDTO> _asignacionesOriginales;
        private List<UsuarioDTO> _empleadosOriginales;
        private List<TareaDTO> _tareasDisponibles;

        public AsignarEmpleadosPage()
        {
            InitializeComponent();
            _asignacionesOriginales = new List<AsignacionTareaDTO>();
            _empleadosOriginales = new List<UsuarioDTO>();
            _tareasDisponibles = new List<TareaDTO>();

            Loaded += AsignarEmpleadosPage_Loaded;
        }

        private void AsignarEmpleadosPage_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                // Verificar permisos (RB-50: Solo ADMINISTRADOR puede asignar)
                // En producción, esto vendría del usuario logueado
                bool esAdministrador = true; // Cambiar por validación real

                if (!esAdministrador)
                {
                    MessageBox.Show(
                        "Solo los administradores pueden asignar tareas a empleados.",
                        "Acceso Denegado",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning
                    );
                    return;
                }

                CargarDatosEjemplo();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Error al cargar los datos: {ex.Message}",
                    "Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error
                );
            }
        }

        #region Carga de Datos de Ejemplo

        private void CargarDatosEjemplo()
        {
            // Cargar tareas disponibles (RB-51: Tareas pendientes o en progreso)
            _tareasDisponibles = new List<TareaDTO>
            {
                new TareaDTO
                {
                    IdTarea = 1,
                    Titulo = "Riego matutino",
                    Estado = "PENDIENTE",
                    TituloCompleto = "#1 - Riego matutino (PENDIENTE)"
                },
                new TareaDTO
                {
                    IdTarea = 2,
                    Titulo = "Aplicación de fertilizante",
                    Estado = "PENDIENTE",
                    TituloCompleto = "#2 - Aplicación de fertilizante (PENDIENTE)"
                },
                new TareaDTO
                {
                    IdTarea = 3,
                    Titulo = "Control de plagas",
                    Estado = "EN_PROGRESO",
                    TituloCompleto = "#3 - Control de plagas (EN_PROGRESO)"
                },
                new TareaDTO
                {
                    IdTarea = 4,
                    Titulo = "Poda de ramas",
                    Estado = "PENDIENTE",
                    TituloCompleto = "#4 - Poda de ramas (PENDIENTE)"
                },
                new TareaDTO
                {
                    IdTarea = 5,
                    Titulo = "Preparación de terreno",
                    Estado = "PENDIENTE",
                    TituloCompleto = "#5 - Preparación de terreno (PENDIENTE)"
                }
            };

            cmbTarea.ItemsSource = _tareasDisponibles;

            // Cargar filtro de tareas
            cmbFiltroTareaAsignacion.Items.Clear();
            cmbFiltroTareaAsignacion.Items.Add(new ComboBoxItem { Content = "Todas las tareas", IsSelected = true });
            foreach (var tarea in _tareasDisponibles)
            {
                cmbFiltroTareaAsignacion.Items.Add(new ComboBoxItem { Content = tarea.TituloCompleto, Tag = tarea.IdTarea });
            }

            // Cargar empleados
            _empleadosOriginales = new List<UsuarioDTO>
            {
                new UsuarioDTO
                {
                    IdUsuario = 1,
                    Cedula = "1234567890",
                    Nombre = "Juan",
                    Apellido = "Pérez",
                    Email = "juan.perez@cultivo.com",
                    Telefono = "3001234567",
                    Estado = "ACTIVO",
                    NombreCompleto = "Juan Pérez",
                    EstadoTexto = "Activo",
                    EstadoBrush = new SolidColorBrush(Color.FromRgb(76, 175, 80))
                },
                new UsuarioDTO
                {
                    IdUsuario = 2,
                    Cedula = "0987654321",
                    Nombre = "María",
                    Apellido = "González",
                    Email = "maria.gonzalez@cultivo.com",
                    Telefono = "3109876543",
                    Estado = "ACTIVO",
                    NombreCompleto = "María González",
                    EstadoTexto = "Activo",
                    EstadoBrush = new SolidColorBrush(Color.FromRgb(76, 175, 80))
                },
                new UsuarioDTO
                {
                    IdUsuario = 3,
                    Cedula = "1122334455",
                    Nombre = "Carlos",
                    Apellido = "Rodríguez",
                    Email = "carlos.rodriguez@cultivo.com",
                    Telefono = "3201122334",
                    Estado = "ACTIVO",
                    NombreCompleto = "Carlos Rodríguez",
                    EstadoTexto = "Activo",
                    EstadoBrush = new SolidColorBrush(Color.FromRgb(76, 175, 80))
                },
                new UsuarioDTO
                {
                    IdUsuario = 4,
                    Cedula = "5566778899",
                    Nombre = "Ana",
                    Apellido = "Martínez",
                    Email = "ana.martinez@cultivo.com",
                    Telefono = "3155667788",
                    Estado = "INACTIVO",
                    NombreCompleto = "Ana Martínez",
                    EstadoTexto = "Inactivo",
                    EstadoBrush = new SolidColorBrush(Color.FromRgb(158, 158, 158))
                },
                new UsuarioDTO
                {
                    IdUsuario = 5,
                    Cedula = "9988776655",
                    Nombre = "Luis",
                    Apellido = "Fernández",
                    Email = "luis.fernandez@cultivo.com",
                    Telefono = "3009988776",
                    Estado = "ACTIVO",
                    NombreCompleto = "Luis Fernández",
                    EstadoTexto = "Activo",
                    EstadoBrush = new SolidColorBrush(Color.FromRgb(76, 175, 80))
                }
            };

            dgEmpleados.ItemsSource = _empleadosOriginales;

            // Cargar asignaciones existentes (RB-52: Estados de ASIGNACION_TAREA)
            _asignacionesOriginales = new List<AsignacionTareaDTO>
            {
                new AsignacionTareaDTO
                {
                    IdAsignacion = 1,
                    IdTarea = 1,
                    IdUsuario = 1,
                    TituloTarea = "Riego matutino",
                    NombreEmpleado = "Juan Pérez",
                    FechaAsignacion = DateTime.Now.AddDays(-2),
                    HorasTrabajadas = 4.5m,
                    Estado = "EN_PROGRESO",
                    EstadoBrush = new SolidColorBrush(Color.FromRgb(52, 152, 219))
                },
                new AsignacionTareaDTO
                {
                    IdAsignacion = 2,
                    IdTarea = 2,
                    IdUsuario = 2,
                    TituloTarea = "Aplicación de fertilizante",
                    NombreEmpleado = "María González",
                    FechaAsignacion = DateTime.Now.AddDays(-1),
                    HorasTrabajadas = 0,
                    Estado = "ASIGNADA",
                    EstadoBrush = new SolidColorBrush(Color.FromRgb(241, 196, 15))
                },
                new AsignacionTareaDTO
                {
                    IdAsignacion = 3,
                    IdTarea = 3,
                    IdUsuario = 3,
                    TituloTarea = "Control de plagas",
                    NombreEmpleado = "Carlos Rodríguez",
                    FechaAsignacion = DateTime.Now.AddDays(-5),
                    HorasTrabajadas = 12.0m,
                    Estado = "HECHA",
                    EstadoBrush = new SolidColorBrush(Color.FromRgb(46, 204, 113))
                },
                new AsignacionTareaDTO
                {
                    IdAsignacion = 4,
                    IdTarea = 4,
                    IdUsuario = 5,
                    TituloTarea = "Poda de ramas",
                    NombreEmpleado = "Luis Fernández",
                    FechaAsignacion = DateTime.Now,
                    HorasTrabajadas = 0,
                    Estado = "ASIGNADA",
                    EstadoBrush = new SolidColorBrush(Color.FromRgb(241, 196, 15))
                }
            };

            dgAsignaciones.ItemsSource = _asignacionesOriginales;
        }

        #endregion

        #region Eventos de Búsqueda de Empleados

        private void BtnBuscar_Click(object sender, RoutedEventArgs e)
        {
            AplicarFiltrosEmpleados();
        }

        private void TxtBuscarEmpleado_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (txtBuscarEmpleado.IsFocused)
            {
                AplicarFiltrosEmpleados();
            }
        }

        private void CmbFiltroEstadoEmpleado_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (IsLoaded)
            {
                AplicarFiltrosEmpleados();
            }
        }

        private void AplicarFiltrosEmpleados()
        {
            try
            {
                var empleadosFiltrados = _empleadosOriginales.AsEnumerable();

                // Filtro de búsqueda
                string busqueda = txtBuscarEmpleado.Text.ToLower();
                if (!string.IsNullOrWhiteSpace(busqueda))
                {
                    empleadosFiltrados = empleadosFiltrados.Where(e =>
                        e.Cedula.Contains(busqueda) ||
                        e.Nombre.ToLower().Contains(busqueda) ||
                        e.Apellido.ToLower().Contains(busqueda) ||
                        e.NombreCompleto.ToLower().Contains(busqueda)
                    );
                }

                // Filtro de estado
                var itemEstado = cmbFiltroEstadoEmpleado.SelectedItem as ComboBoxItem;
                string filtroEstado = itemEstado?.Content.ToString();

                if (filtroEstado == "Activos")
                {
                    empleadosFiltrados = empleadosFiltrados.Where(e => e.Estado == "ACTIVO");
                }
                else if (filtroEstado == "Inactivos")
                {
                    empleadosFiltrados = empleadosFiltrados.Where(e => e.Estado == "INACTIVO");
                }

                dgEmpleados.ItemsSource = empleadosFiltrados.ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al filtrar empleados: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        #endregion

        #region Eventos de Placeholder

        private void TxtBuscarEmpleado_GotFocus(object sender, RoutedEventArgs e)
        {
            txtBuscarEmpleadoPlaceholder.Visibility = Visibility.Collapsed;
        }

        private void TxtBuscarEmpleado_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBuscarEmpleado.Text))
            {
                txtBuscarEmpleadoPlaceholder.Visibility = Visibility.Visible;
            }
        }

        private void TxtBuscarAsignacion_GotFocus(object sender, RoutedEventArgs e)
        {
            txtBuscarAsignacionPlaceholder.Visibility = Visibility.Collapsed;
        }

        private void TxtBuscarAsignacion_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBuscarAsignacion.Text))
            {
                txtBuscarAsignacionPlaceholder.Visibility = Visibility.Visible;
            }
        }

        #endregion

        #region Eventos de Asignación

        private void BtnSeleccionarEmpleado_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var button = sender as Button;
                _empleadoSeleccionado = button?.Tag as UsuarioDTO;

                if (_empleadoSeleccionado != null)
                {
                    // Validar que el empleado esté activo
                    if (_empleadoSeleccionado.Estado != "ACTIVO")
                    {
                        MessageBox.Show(
                            "No se puede asignar tareas a empleados inactivos.",
                            "Validación",
                            MessageBoxButton.OK,
                            MessageBoxImage.Warning
                        );
                        _empleadoSeleccionado = null;
                        return;
                    }

                    txtEmpleadoSeleccionado.Text = $"✅ Seleccionado: {_empleadoSeleccionado.NombreCompleto}";
                    txtEmpleadoSeleccionado.Foreground = new SolidColorBrush(Color.FromRgb(76, 175, 80));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al seleccionar empleado: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnAsignar_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Validaciones
                if (cmbTarea.SelectedItem == null)
                {
                    MessageBox.Show("Debe seleccionar una tarea (RB-51).", "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (_empleadoSeleccionado == null)
                {
                    MessageBox.Show("Debe seleccionar un empleado.", "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var tareaSeleccionada = cmbTarea.SelectedItem as TareaDTO;
                var estadoItem = cmbEstadoAsignacion.SelectedItem as ComboBoxItem;
                string estado = estadoItem?.Content.ToString() ?? "ASIGNADA";

                // Validar que no exista una asignación activa
                var asignacionExistente = _asignacionesOriginales.FirstOrDefault(a =>
                    a.IdTarea == tareaSeleccionada.IdTarea &&
                    a.IdUsuario == _empleadoSeleccionado.IdUsuario &&
                    (a.Estado == "ASIGNADA" || a.Estado == "EN_PROGRESO")
                );

                if (asignacionExistente != null)
                {
                    MessageBox.Show(
                        $"El empleado {_empleadoSeleccionado.NombreCompleto} ya tiene asignada esta tarea.",
                        "Validación",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning
                    );
                    return;
                }

                // Confirmar asignación
                var result = MessageBox.Show(
                    $"¿Confirmar asignación?\n\n" +
                    $"Tarea: {tareaSeleccionada.Titulo}\n" +
                    $"Empleado: {_empleadoSeleccionado.NombreCompleto}\n" +
                    $"Estado inicial: {estado}",
                    "Confirmar Asignación",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question
                );

                if (result == MessageBoxResult.Yes)
                {
                    // Crear nueva asignación (RB-52: Estados de ASIGNACION_TAREA)
                    var nuevaAsignacion = new AsignacionTareaDTO
                    {
                        IdAsignacion = _asignacionesOriginales.Count + 1,
                        IdTarea = tareaSeleccionada.IdTarea,
                        IdUsuario = _empleadoSeleccionado.IdUsuario,
                        TituloTarea = tareaSeleccionada.Titulo,
                        NombreEmpleado = _empleadoSeleccionado.NombreCompleto,
                        FechaAsignacion = DateTime.Now,
                        HorasTrabajadas = 0,
                        Estado = estado,
                        EstadoBrush = ObtenerColorEstado(estado)
                    };

                    _asignacionesOriginales.Add(nuevaAsignacion);
                    dgAsignaciones.Items.Refresh();

                    MessageBox.Show(
                        "Tarea asignada exitosamente.",
                        "Éxito",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information
                    );

                    LimpiarFormulario();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al asignar tarea: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnLimpiar_Click(object sender, RoutedEventArgs e)
        {
            LimpiarFormulario();
        }

        private void LimpiarFormulario()
        {
            cmbTarea.SelectedIndex = -1;
            cmbEstadoAsignacion.SelectedIndex = 0;
            txtBuscarEmpleado.Clear();
            txtBuscarEmpleadoPlaceholder.Visibility = Visibility.Visible;
            cmbFiltroEstadoEmpleado.SelectedIndex = 0;
            _empleadoSeleccionado = null;
            txtEmpleadoSeleccionado.Text = "Ningún empleado seleccionado";
            txtEmpleadoSeleccionado.Foreground = new SolidColorBrush(Color.FromRgb(107, 114, 128));
            dgEmpleados.SelectedItem = null;
            dgEmpleados.ItemsSource = _empleadosOriginales;
        }

        #endregion

        #region Búsqueda y Filtrado de Asignaciones

        private void TxtBuscarAsignacion_TextChanged(object sender, TextChangedEventArgs e)
        {
            AplicarFiltrosAsignaciones();
        }

        private void CmbFiltroAsignacion_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (IsLoaded)
            {
                AplicarFiltrosAsignaciones();
            }
        }

        private void AplicarFiltrosAsignaciones()
        {
            try
            {
                var asignacionesFiltradas = _asignacionesOriginales.AsEnumerable();

                // Filtro de búsqueda
                string busqueda = txtBuscarAsignacion.Text.ToLower();
                if (!string.IsNullOrWhiteSpace(busqueda))
                {
                    asignacionesFiltradas = asignacionesFiltradas.Where(a =>
                        a.TituloTarea.ToLower().Contains(busqueda) ||
                        a.NombreEmpleado.ToLower().Contains(busqueda)
                    );
                }

                // Filtro de tarea
                var itemTarea = cmbFiltroTareaAsignacion.SelectedItem as ComboBoxItem;
                if (itemTarea != null && itemTarea.Tag != null)
                {
                    int idTarea = (int)itemTarea.Tag;
                    asignacionesFiltradas = asignacionesFiltradas.Where(a => a.IdTarea == idTarea);
                }

                // Filtro de estado
                var itemEstado = cmbFiltroEstadoAsignacion.SelectedItem as ComboBoxItem;
                string filtroEstado = itemEstado?.Content.ToString();
                if (filtroEstado != null && filtroEstado != "Todos los estados")
                {
                    asignacionesFiltradas = asignacionesFiltradas.Where(a => a.Estado == filtroEstado);
                }

                dgAsignaciones.ItemsSource = asignacionesFiltradas.ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al filtrar asignaciones: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        #endregion

        #region Eventos de Gestión de Asignaciones

        private void BtnVerAsignacion_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var button = sender as Button;
                var asignacion = button?.Tag as AsignacionTareaDTO;

                if (asignacion != null)
                {
                    string mensaje = $"DETALLES DE LA ASIGNACIÓN\n\n" +
                                   $"ID Asignación: {asignacion.IdAsignacion}\n" +
                                   $"Tarea: {asignacion.TituloTarea}\n" +
                                   $"Empleado: {asignacion.NombreEmpleado}\n" +
                                   $"Fecha de Asignación: {asignacion.FechaAsignacion:dd/MM/yyyy HH:mm}\n" +
                                   $"Estado: {asignacion.Estado}\n" +
                                   $"Horas Trabajadas: {asignacion.HorasTrabajadas:F1} horas";

                    MessageBox.Show(mensaje, "Detalles de Asignación", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al ver detalles: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnCancelarAsignacion_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // RB-53: Solo ADMIN puede cancelar
                bool esAdministrador = true; // En producción validar usuario real

                if (!esAdministrador)
                {
                    MessageBox.Show(
                        "Solo los administradores pueden cancelar asignaciones (RB-53).",
                        "Acceso Denegado",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning
                    );
                    return;
                }

                var button = sender as Button;
                var asignacion = button?.Tag as AsignacionTareaDTO;

                if (asignacion != null)
                {
                    // Validar que la asignación no esté ya cancelada o completada
                    if (asignacion.Estado == "CANCELADA")
                    {
                        MessageBox.Show("Esta asignación ya está cancelada.", "Validación", MessageBoxButton.OK, MessageBoxImage.Information);
                        return;
                    }

                    if (asignacion.Estado == "HECHA")
                    {
                        MessageBox.Show("No se puede cancelar una asignación completada.", "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    var result = MessageBox.Show(
                        $"¿Está seguro de cancelar esta asignación?\n\n" +
                        $"Tarea: {asignacion.TituloTarea}\n" +
                        $"Empleado: {asignacion.NombreEmpleado}\n\n" +
                        $"Esta acción no se puede deshacer.",
                        "Confirmar Cancelación",
                        MessageBoxButton.YesNo,
                        MessageBoxImage.Warning
                    );

                    if (result == MessageBoxResult.Yes)
                    {
                        asignacion.Estado = "CANCELADA";
                        asignacion.EstadoBrush = ObtenerColorEstado("CANCELADA");
                        dgAsignaciones.Items.Refresh();

                        MessageBox.Show(
                            "Asignación cancelada exitosamente.",
                            "Éxito",
                            MessageBoxButton.OK,
                            MessageBoxImage.Information
                        );
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cancelar asignación: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        #endregion

        #region Métodos Auxiliares

       private SolidColorBrush ObtenerColorEstado(string estado)
{
    switch (estado)
    {
        case "ASIGNADA":
            return new SolidColorBrush(Color.FromRgb(241, 196, 15)); // Amarillo

        case "EN_PROGRESO":
            return new SolidColorBrush(Color.FromRgb(52, 152, 219)); // Azul

        case "HECHA":
            return new SolidColorBrush(Color.FromRgb(46, 204, 113)); // Verde

        case "CANCELADA":
            return new SolidColorBrush(Color.FromRgb(231, 76, 60));  // Rojo

        default:
            return new SolidColorBrush(Color.FromRgb(149, 165, 166)); // Gris
    }
}


        #endregion
    }

    #region DTOs

    public class TareaDTO
    {
        public int IdTarea { get; set; }
        public string Titulo { get; set; }
        public string Estado { get; set; }
        public string TituloCompleto { get; set; }
    }

    public class UsuarioDTO
    {
        public int IdUsuario { get; set; }
        public string Cedula { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Email { get; set; }
        public string Telefono { get; set; }
        public string Estado { get; set; }
        public string NombreCompleto { get; set; }
        public string EstadoTexto { get; set; }
        public SolidColorBrush EstadoBrush { get; set; }
    }

    public class AsignacionTareaDTO
    {
        public int IdAsignacion { get; set; }
        public int IdTarea { get; set; }
        public int IdUsuario { get; set; }
        public string TituloTarea { get; set; }
        public string NombreEmpleado { get; set; }
        public DateTime FechaAsignacion { get; set; }
        public decimal HorasTrabajadas { get; set; }
        public string Estado { get; set; }
        public SolidColorBrush EstadoBrush { get; set; }
    }

    #endregion
}