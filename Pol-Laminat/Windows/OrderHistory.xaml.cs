using Pol_Laminat.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Pol_Laminat.Windows
{
    public partial class OrderHistory : Window
    {
        private readonly List<OrderShow> orders = []; //Список для вывода истории
        public OrderHistory()
        {
            InitializeComponent();
            PolLaminatContext context = new();
            PartnerList.ItemsSource = context.Partners.ToList();
            context.Dispose();
            OrderList.ItemsSource = orders;
        }
        //Выбор партнёра для просмотра истории
        private void PartnerSelect(object sender, EventArgs e)
        {
            if (PartnerList.Items.CurrentItem != null)
            {
                orders.Clear();
                PolLaminatContext context = new();
                foreach (Order order in context.Orders.Where(o => o.OPaId == Convert.ToInt32((sender as Button).Tag)).ToList())
                {
                    orders.Add(new OrderShow(order, context));
                }
                OrderList.Items.Refresh();
            }
        }


        //Класс для вывода истории заказов
        private class OrderShow
        {
            public string OName { get; set; }
            public DateOnly ODate { get; set; }
            public int ONumber { get; set; }
            public OrderShow(Order order, PolLaminatContext context)
            {
                ODate = DateOnly.FromDateTime(order.ODate);
                ONumber = order.ONumber;
                OName = context.Products.Find(order.OPArticle).PName;
            }
        }

        private void BackClick(object sender, RoutedEventArgs e) => Close();
    }
}
