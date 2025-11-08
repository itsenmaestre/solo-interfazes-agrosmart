using System.Windows;
using System.Windows.Controls;

namespace Gui
{
    public partial class AdmminView : Window
    {
        public AdmminView()
        {
            InitializeComponent();

            MenuListBox.SelectedIndex = 0;

        }

        private void MenuListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (MenuListBox.SelectedItem is ListBoxItem item)
            {
                string tag = item.Tag.ToString();

                switch (tag)
                {
                    case "📦":
                        AdminFrame.Navigate(new SuministrosPage());

                        break;
                    case "✅":
                        AdminFrame.Navigate(new CrearTareasPage());
                        break;
                    case "👥":
                        AdminFrame.Navigate(new AsignarEmpleadosPage());
                        break;
                    case "🌾":
                        AdminFrame.Navigate(new AyudaPage());
                        break;

                    case "🌽":
                        AdminFrame.Navigate(new AyudaPage());
                        break;
                }
            }
        }



        private void BtnCerrarSesion_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show(
                "¿Estás seguro que deseas cerrar sesión?",
                "Cerrar Sesión",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                MainWindow mainWindow = new MainWindow();
                mainWindow.Show();
                this.Close();
            }
        }
    }
}
