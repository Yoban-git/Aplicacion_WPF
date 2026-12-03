using App_Escritorio1.ViewModels;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace App_Escritorio1
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow(FacturasViewModel vm)
        {
            InitializeComponent();

            DataContext = vm;

            // Carga el combo de países al abrir la ventana
            Loaded += async (_, _) => await vm.CargarPaisesCommand.ExecuteAsync(null);
        }
    }
}