using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Gui
{
    public partial class MistareasPage : Page
    {
        private ObservableCollection<AsignacionTarea> tareasAsignadas;
        private ObservableCollection<AsignacionTarea> tareasFiltradas;

        // Simulación del empleado logueado (en producción viene de sesión)
        private int idEmpleadoActual = 1;
        private string nombreEmpleado = "Juan Pérez";

        public MistareasPage ()
        {
            InitializeComponent();

            tareasAsignadas = new ObservableCollection<AsignacionTarea>();
            tareasFiltradas = new ObservableCollection<AsignacionTarea>();

            dgTareas.ItemsSource = tareasFiltradas;

            CargarDatosEjemplo();
            ActualizarResumen();
        }

        private void CargarDatosEjemplo()
        {
            // Tareas de ejemplo
            tareasAsignadas.Add(new AsignacionTarea
            {
                IdAsignacion = 1,
                IdTarea = 1,
                Titulo = "Aplicación de Fertilizante NPK",
                CultivoNombre = "Maíz - Lote A",
                FechaProgramada = DateTime.Today,
                FechaAsignacion = DateTime.Today.AddDays(-2),
                Estado = "ASIGNADA",
                Prioridad = "URGENTE",
                HorasTrabajadas = 0,
                Descripcion = "Aplicar fertilizante en todo el lote siguiendo las dosis recomendadas"
            });

            tareasAsignadas.Add(new AsignacionTarea
            {
                IdAsignacion = 2,
                IdTarea = 2,
                Titulo = "Control de Malezas Zona Norte",
                CultivoNombre = "Arroz - Lote B",
                FechaProgramada = DateTime.Today.AddDays(-1),
                FechaAsignacion = DateTime.Today.AddDays(-3),
                Estado = "EN_PROGRESO",
                Prioridad = "ALTA",
                HorasTrabajadas = 4.5m,
                Descripcion = "Realizar control manual y químico de malezas"
            });

            tareasAsignadas.Add(new AsignacionTarea
            {
                IdAsignacion = 3,
                IdTarea = 3,
                Titulo = "Riego por Aspersión",
                CultivoNombre = "Café - Lote C",
                FechaProgramada = DateTime.Today,
                FechaAsignacion = DateTime.Today.AddDays(-1),
                Estado = "EN_PROGRESO",
                Prioridad = "MEDIA",
                HorasTrabajadas = 2.0m,
                Descripcion = "Activar sistema de riego durante 4 horas"
            });

            tareasAsignadas.Add(new AsignacionTarea
            {
                IdAsignacion = 4,
                IdTarea = 4,
                Titulo = "Limpieza de Canales de Riego",
                CultivoNombre = "Plátano - Lote D",
                FechaProgramada = DateTime.Today.AddDays(1),
                FechaAsignacion = DateTime.Today,
                Estado = "ASIGNADA",
                Prioridad = "BAJA",
                HorasTrabajadas = 0,
                Descripcion = "Remover sedimentos y maleza de los canales"
            });

            tareasAsignadas.Add(new AsignacionTarea
            {
                IdAsignacion = 5,
                IdTarea = 5,
                Titulo = "Cosecha de Café - Primera Pasada",
                CultivoNombre = "Café - Lote C",
                FechaProgramada = DateTime.Today.AddDays(-5),
                FechaAsignacion = DateTime.Today.AddDays(-7),
                Estado = "HECHA",
                Prioridad = "ALTA",
                HorasTrabajadas = 8.0m,
                Descripcion = "Recolección manual de granos maduros"
            });

            tareasAsignadas.Add(new AsignacionTarea
            {
                IdAsignacion = 6,
                IdTarea = 6,
                Titulo = "Poda de Plantas",
                CultivoNombre = "Plátano - Lote D",
                FechaProgramada = DateTime.Today.AddDays(-3),
                FechaAsignacion = DateTime.Today.AddDays(-4),
                Estado = "HECHA",
                Prioridad = "MEDIA",
                HorasTrabajadas = 6.0m,
                Descripcion = "Poda sanitaria y formación de plantas"
            });

            ActualizarLista();
        }

        private void ActualizarResumen()
        {
            // RB-52: Contar tareas por estado
            int asignadas = tareasAsignadas.Count(t => t.Estado == "ASIGNADA");
            int enProgreso = tareasAsignadas.Count(t => t.Estado == "EN_PROGRESO");
            int hechas = tareasAsignadas.Count(t => t.Estado == "HECHA");

            // RB-54, RB-K4: Calcular horas trabajadas en la semana
            DateTime inicioSemana = DateTime.Today.AddDays(-(int)DateTime.Today.DayOfWeek);
            decimal horasSemana = tareasAsignadas
                .Where(t => t.FechaAsignacion >= inicioSemana)
                .Sum(t => t.HorasTrabajadas);

            txtTotalAsignadas.Text = asignadas.ToString();
            txtTotalEnProgreso.Text = enProgreso.ToString();
            txtTotalHechas.Text = hechas.ToString();
            txtTotalHoras.Text = horasSemana.ToString("0.0");
        }

        private void BtnVer_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var tarea = button?.Tag as AsignacionTarea;

            if (tarea != null)
            {
                string mensaje = $"📋 DETALLE DE LA TAREA\n\n" +
                    $"Título: {tarea.Titulo}\n" +
                    $"Cultivo: {tarea.CultivoNombre}\n" +
                    $"Estado: {tarea.Estado}\n" +
                    $"Prioridad: {tarea.Prioridad}\n" +
                    $"Fecha Programada: {tarea.FechaProgramada:dd/MM/yyyy}\n" +
                    $"Fecha Asignación: {tarea.FechaAsignacion:dd/MM/yyyy HH:mm}\n" +
                    $"Horas Trabajadas: {tarea.HorasTrabajadas}h\n\n" +
                    $"Descripción:\n{tarea.Descripcion}";

                MessageBox.Show(mensaje, "Detalle de Tarea",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void BtnIniciar_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var tarea = button?.Tag as AsignacionTarea;

            if (tarea != null)
            {
                // RB-53: ASIGNADA → EN_PROGRESO
                if (tarea.Estado != "ASIGNADA")
                {
                    MessageBox.Show("Solo se pueden iniciar tareas con estado ASIGNADA.\n\n" +
                        "RB-53: La transición permitida es ASIGNADA → EN_PROGRESO.",
                        "Estado Inválido", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var resultado = MessageBox.Show(
                    $"¿Desea iniciar la tarea '{tarea.Titulo}'?\n\n" +
                    $"El estado cambiará de ASIGNADA a EN_PROGRESO.",
                    "Iniciar Tarea",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (resultado == MessageBoxResult.Yes)
                {
                    tarea.Estado = "EN_PROGRESO";
                    ActualizarLista();
                    ActualizarResumen();

                    MessageBox.Show("✅ Tarea iniciada correctamente.\n\n" +
                        "No olvide registrar las horas trabajadas.",
                        "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
        }

        private void BtnRegistrarHoras_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var tarea = button?.Tag as AsignacionTarea;

            if (tarea != null)
            {
                // RB-54: Solo el EMPLEADO asignado puede reportar horas
                if (tarea.Estado == "ASIGNADA")
                {
                    MessageBox.Show("Debe iniciar la tarea antes de registrar horas.",
                        "Información", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                if (tarea.Estado == "HECHA")
                {
                    MessageBox.Show("Esta tarea ya está completada.\n\n" +
                        "Si necesita ajustar las horas, contacte al administrador.",
                        "Información", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                // Crear ventana de diálogo simple para ingresar horas
                var dialog = new Window
                {
                    Title = "Registrar Horas Trabajadas",
                    Width = 400,
                    Height = 250,
                    WindowStartupLocation = WindowStartupLocation.CenterScreen,
                    ResizeMode = ResizeMode.NoResize
                };

                var panel = new StackPanel { Margin = new Thickness(20) };

                panel.Children.Add(new TextBlock
                {
                    Text = $"Tarea: {tarea.Titulo}",
                    FontSize = 14,
                    FontWeight = FontWeights.Bold,
                    Margin = new Thickness(0, 0, 0, 10)
                });

                panel.Children.Add(new TextBlock
                {
                    Text = $"Horas actuales: {tarea.HorasTrabajadas}h",
                    FontSize = 12,
                    Foreground = new SolidColorBrush(Colors.Gray),
                    Margin = new Thickness(0, 0, 0, 15)
                });

                panel.Children.Add(new TextBlock
                {
                    Text = "Horas a agregar:",
                    FontSize = 13,
                    Margin = new Thickness(0, 0, 0, 5)
                });

                var txtHoras = new TextBox
                {
                    FontSize = 14,
                    Padding = new Thickness(10),
                    Text = "1.0"
                };
                panel.Children.Add(txtHoras);

                panel.Children.Add(new TextBlock
                {
                    Text = "RB-54: Las horas deben ser mayor o igual a 0",
                    FontSize = 11,
                    Foreground = new SolidColorBrush(Colors.Gray),
                    Margin = new Thickness(0, 5, 0, 15)
                });

                var btnPanel = new StackPanel
                {
                    Orientation = Orientation.Horizontal,
                    HorizontalAlignment = HorizontalAlignment.Right
                };

                var btnCancelar = new Button
                {
                    Content = "Cancelar",
                    Width = 80,
                    Height = 35,
                    Margin = new Thickness(0, 0, 10, 0)
                };
                btnCancelar.Click += (s, args) => dialog.Close();

                var btnGuardar = new Button
                {
                    Content = "Guardar",
                    Width = 80,
                    Height = 35,
                    Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#2F5233")),
                    Foreground = new SolidColorBrush(Colors.White)
                };
                btnGuardar.Click += (s, args) =>
                {
                    // RB-54: HORAS_TRABAJADAS ≥ 0
                    if (!decimal.TryParse(txtHoras.Text, out decimal horas) || horas < 0)
                    {
                        MessageBox.Show("Las horas deben ser un número mayor o igual a 0.\n\nRB-54",
                            "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    tarea.HorasTrabajadas += horas;
                    ActualizarLista();
                    ActualizarResumen();
                    dialog.Close();

                    MessageBox.Show($"✅ Se registraron {horas}h correctamente.\n\n" +
                        $"Total acumulado: {tarea.HorasTrabajadas}h",
                        "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);
                };

                btnPanel.Children.Add(btnCancelar);
                btnPanel.Children.Add(btnGuardar);
                panel.Children.Add(btnPanel);

                dialog.Content = panel;
                dialog.ShowDialog();
            }
        }

        private void BtnCompletar_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var tarea = button?.Tag as AsignacionTarea;

            if (tarea != null)
            {
                // RB-53: EN_PROGRESO → HECHA
                if (tarea.Estado != "EN_PROGRESO")
                {
                    MessageBox.Show("Solo se pueden completar tareas con estado EN_PROGRESO.\n\n" +
                        "RB-53: La transición permitida es EN_PROGRESO → HECHA.",
                        "Estado Inválido", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var resultado = MessageBox.Show(
                    $"¿Desea marcar como completada la tarea '{tarea.Titulo}'?\n\n" +
                    $"Horas trabajadas: {tarea.HorasTrabajadas}h\n\n" +
                    $"El estado cambiará a HECHA y no se podrá modificar.",
                    "Completar Tarea",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (resultado == MessageBoxResult.Yes)
                {
                    tarea.Estado = "HECHA";
                    ActualizarLista();
                    ActualizarResumen();

                    MessageBox.Show("✅ Tarea completada exitosamente.\n\n" +
                        "¡Excelente trabajo!",
                        "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
        }

        private void TxtBuscar_TextChanged(object sender, TextChangedEventArgs e)
        {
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

        private void CmbFiltro_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            AplicarFiltros();
        }

        private void AplicarFiltros()
        {
            if (tareasAsignadas == null) return;

            var filtro = txtBuscar?.Text?.ToLower() ?? "";
            var estadoSeleccionado = (cmbFiltroEstado?.SelectedItem as ComboBoxItem)?.Content.ToString();
            var fechaSeleccionada = (cmbFiltroFecha?.SelectedItem as ComboBoxItem)?.Content.ToString();

            var resultado = tareasAsignadas.AsEnumerable();

            // Filtro por búsqueda
            if (!string.IsNullOrWhiteSpace(filtro))
            {
                resultado = resultado.Where(t =>
                    t.Titulo.ToLower().Contains(filtro) ||
                    t.CultivoNombre.ToLower().Contains(filtro) ||
                    t.Descripcion.ToLower().Contains(filtro));
            }

            // Filtro por estado
            if (estadoSeleccionado != null && estadoSeleccionado != "Todos los estados")
            {
                resultado = resultado.Where(t => t.Estado == estadoSeleccionado);
            }

            // Filtro por fecha
            if (fechaSeleccionada != null && fechaSeleccionada != "Todas las fechas")
            {
                switch (fechaSeleccionada)
                {
                    case "Hoy":
                        resultado = resultado.Where(t => t.FechaProgramada.Date == DateTime.Today);
                        break;
                    case "Esta semana":
                        DateTime inicioSemana = DateTime.Today.AddDays(-(int)DateTime.Today.DayOfWeek);
                        DateTime finSemana = inicioSemana.AddDays(7);
                        resultado = resultado.Where(t => t.FechaProgramada >= inicioSemana && t.FechaProgramada < finSemana);
                        break;
                    case "Este mes":
                        resultado = resultado.Where(t => t.FechaProgramada.Month == DateTime.Today.Month &&
                                                         t.FechaProgramada.Year == DateTime.Today.Year);
                        break;
                    case "Atrasadas":
                        resultado = resultado.Where(t => t.FechaProgramada < DateTime.Today && t.Estado != "HECHA");
                        break;
                }
            }

            ActualizarLista(resultado.ToList());
        }

        private void ActualizarLista(List<AsignacionTarea> lista = null)
        {
            tareasFiltradas.Clear();
            var items = lista ?? tareasAsignadas.ToList();

            foreach (var tarea in items.OrderBy(t => t.FechaProgramada))
            {
                tareasFiltradas.Add(tarea);
            }
        }
    }

    // Clase AsignacionTarea basada en las reglas de negocio
    public class AsignacionTarea : INotifyPropertyChanged
    {
        private string estado;
        private decimal horasTrabajadas;

        public event PropertyChangedEventHandler PropertyChanged;

        public int IdAsignacion { get; set; }
        public int IdTarea { get; set; }
        public int IdEmpleado { get; set; }
        public int IdAdminAsignador { get; set; }

        public string Titulo { get; set; }
        public string Descripcion { get; set; }
        public string CultivoNombre { get; set; }

        public DateTime FechaProgramada { get; set; }
        public DateTime FechaAsignacion { get; set; }

        // RB-52: Estados: ASIGNADA, EN_PROGRESO, HECHA, CANCELADA
        public string Estado
        {
            get => estado;
            set
            {
                estado = value;
                OnPropertyChanged(nameof(Estado));
                OnPropertyChanged(nameof(EstadoBrush));
            }
        }

        public string Prioridad { get; set; }

        // RB-54: HORAS_TRABAJADAS ≥ 0
        public decimal HorasTrabajadas
        {
            get => horasTrabajadas;
            set
            {
                if (value < 0) value = 0;
                horasTrabajadas = value;
                OnPropertyChanged(nameof(HorasTrabajadas));
            }
        }

        // Propiedades calculadas para la UI
        public Brush EstadoBrush
        {
            get
            {
                return Estado switch
                {
                    "ASIGNADA" => new SolidColorBrush((Color)ColorConverter.ConvertFromString("#F39C12")), // Naranja
                    "EN_PROGRESO" => new SolidColorBrush((Color)ColorConverter.ConvertFromString("#3498DB")), // Azul
                    "HECHA" => new SolidColorBrush((Color)ColorConverter.ConvertFromString("#27AE60")), // Verde
                    "CANCELADA" => new SolidColorBrush((Color)ColorConverter.ConvertFromString("#95A5A6")), // Gris
                    _ => new SolidColorBrush((Color)ColorConverter.ConvertFromString("#95A5A6"))
                };
            }
        }

        public Brush PrioridadBrush
        {
            get
            {
                return Prioridad switch
                {
                    "URGENTE" => new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFEBEE")),
                    "ALTA" => new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFF3E0")),
                    "MEDIA" => new SolidColorBrush((Color)ColorConverter.ConvertFromString("#E8F5E9")),
                    "BAJA" => new SolidColorBrush((Color)ColorConverter.ConvertFromString("#E3F2FD")),
                    _ => new SolidColorBrush((Color)ColorConverter.ConvertFromString("#F5F5F5"))
                };
            }
        }

        public string PrioridadIcono
        {
            get
            {
                return Prioridad switch
                {
                    "URGENTE" => "🔥",
                    "ALTA" => "⬆️",
                    "MEDIA" => "➡️",
                    "BAJA" => "⬇️",
                    _ => "➖"
                };
            }
        }

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}