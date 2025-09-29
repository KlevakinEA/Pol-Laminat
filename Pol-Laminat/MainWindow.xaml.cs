using Pol_Laminat.Models;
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

namespace Pol_Laminat
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            Update();
        }
        public void Update()
        {
            PolLaminatContext context = new();
            PartnerList.ItemsSource = context.Partners.ToList();
            context.Dispose();
        }

        private void PartnerRedact(object sender, RoutedEventArgs e)
        {
            Windows.Partner window = new(Convert.ToInt32((sender as Button).Tag));
            Hide();
            window.Closed += WindowClosed;
            window.Title = "Редактирование партнёра";
            window.ShowDialog();
        }

        private void PartnerCreate(object sender, RoutedEventArgs e)
        {
            Windows.Partner window = new(null);
            Hide();
            window.Closed += WindowClosed;
            window.Title = "Создание партнёра";
            window.ShowDialog();
        }

        private void OrderHistoryShow(object sender, RoutedEventArgs e)
        {
            Windows.OrderHistory window = new();
            Hide();
            window.Closed += WindowClosed;
            window.ShowDialog();
        }

        private void WindowClosed(object? sender, EventArgs e)
        {
            Visibility = Visibility.Visible;
            Update();
        }
    }
}