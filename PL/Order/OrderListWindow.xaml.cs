using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using BlApi;

namespace PL.Order
{

    public partial class OrderListWindow : Window
    {
        private const int ADMIN_ID = 12345674; /// זה לא טוב!!

        static readonly IBl s_bl = Factory.Get();

        public IEnumerable<BO.OrderInList> OrderList
        {
            get => (IEnumerable<BO.OrderInList>)GetValue(OrderListProperty);
            set => SetValue(OrderListProperty, value);
        }

        public static readonly DependencyProperty OrderListProperty =
            DependencyProperty.Register(nameof(OrderList),
                typeof(IEnumerable<BO.OrderInList>),
                typeof(OrderListWindow));

        public BO.OrderStatus? SelectedOrderStatus
        {
            get => (BO.OrderStatus?)GetValue(SelectedOrderStatusProperty);
            set => SetValue(SelectedOrderStatusProperty, value);
        }

        public static readonly DependencyProperty SelectedOrderStatusProperty =
            DependencyProperty.Register(nameof(SelectedOrderStatus),
                typeof(BO.OrderStatus?),
                typeof(OrderListWindow),
                new PropertyMetadata(null, OnFilterChanged));

        public OrderListWindow()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            LoadOrders();
            s_bl.Orders.AddObserver(LoadOrders);
        }

        private void Window_Closed(object sender, EventArgs e)
        {
            s_bl.Orders.RemoveObserver(LoadOrders);
        }

        private void LoadOrders()
        {
            try
            {
                Dispatcher.Invoke(() =>
                {
                    OrderList = s_bl.Orders.ReadAll(ADMIN_ID);
                });
            }
            catch (BO.BLUnauthorizedException)
            {
                MessageBox.Show(
                    "You do not have permission to view the orders list.",
                    "Access Denied",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
            }
        }


        private static void OnFilterChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is OrderListWindow window)
                window.ApplyFilter();
        }

        private void ApplyFilter()
        {
            try
            {
                if (SelectedOrderStatus == null)
                    OrderList = s_bl.Orders.ReadAll(ADMIN_ID);
                else
                    OrderList = s_bl.Orders.ReadAll(ADMIN_ID)
                        .Where(o => o.OrderStatus == SelectedOrderStatus);
            }
            catch (BO.BLUnauthorizedException)
            {
                MessageBox.Show(
                    "You do not have permission to filter the orders.",
                    "Access Denied",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
            }
        }


    }
}