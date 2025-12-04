using System.Diagnostics;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using SmartShelf.ViewModels;

namespace SmartShelf
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private MainVM _mainVM;
        public MainWindow()
        {
            InitializeComponent();
            _mainVM = new MainVM();
            DataContext = _mainVM;

        }

        private void Connect_Clicked(object sender, MouseButtonEventArgs e)
        {
            _= _mainVM.ConnectComPort();
        }

        private void Window_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            Debug.WriteLine(this.ActualWidth + "px");
            if(this.ActualWidth > 1366)
            {
                ConnectButton.Width = 140;
                ConnectButton.Height = 80;
            }
            else
            {
                ConnectButton.Width = 100;
                ConnectButton.Height = 50;
            }
        }
    }
}