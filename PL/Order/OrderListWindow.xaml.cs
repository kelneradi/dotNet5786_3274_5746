using System;
using System.Collections.Generic;
using System.Windows;
using BlApi;

namespace PL.Order
{
    /// <summary>
    /// Interaction logic for OrderListWindow.xaml
    /// </summary>
    public partial class OrderListWindow : Window
    {
        private static readonly IBl s_bl = Factory.Get();

        private const int ADMIN_ID = 12345674;

        /// <summary>
        /// List of orders displayed in the grid.
        /// </summary>
        public IEnumerable<BO.OrderInList> OrderList
        {
            get => (IEnumerable<BO.OrderInList>)GetValue(OrderListProperty);
            set => SetValue(OrderListProperty, value);
        }

        public static readonly DependencyProperty OrderListProperty =
            DependencyProperty.Register(
                nameof(OrderList),
                typeof(IEnumerable<BO.OrderInList>),
                typeof(OrderListWindow));

        public OrderListWindow()
        {
            InitializeComponent();
        }
        public BO.OrderInList? SelectedOrder { get; set; }


        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            LoadOrders();
            s_bl.Orders.AddObserver(LoadOrders);
        }

        private void Window_Closed(object sender, EventArgs e)
        {
            s_bl.Orders.RemoveObserver(LoadOrders);
        }
        private void AddOrder_Click(object sender, RoutedEventArgs e)
        {
            var win = new OrderWindow(ADMIN_ID);
            win.ShowDialog();
        }
        private void OrdersGrid_DoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if ((sender as System.Windows.Controls.DataGrid)?.SelectedItem
                is BO.OrderInList selected)
            {
                var fullOrder = s_bl.Orders.GetOrder(ADMIN_ID, selected.OrderId);
                var win = new OrderWindow(ADMIN_ID, fullOrder);
                win.ShowDialog();
            }
        }
        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedOrder == null)
            {
                MessageBox.Show(
                    "Please select an order to delete.",
                    "No selection",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show(
                $"Are you sure you want to delete order #{SelectedOrder.OrderId}?",
                "Confirm delete",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result != MessageBoxResult.Yes)
                return;

            try
            {
                s_bl.Orders.DeleteOrder(ADMIN_ID, SelectedOrder.OrderId);
            }
            catch (BO.BLUnauthorizedException)
            {
                MessageBox.Show(
                    "You do not have permission to delete orders.",
                    "Access denied",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }



        private void LoadOrders()
        {
            try
            {
                OrderList = s_bl.Orders.ReadAll(ADMIN_ID);
            }
            catch (BO.BLUnauthorizedException)
            {
                MessageBox.Show(
                    "You do not have permission to view the orders list.",
                    "Access denied",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }
    }
}
