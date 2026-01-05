using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using BlApi;
using BO;

namespace PL.Order
{
    public partial class OrderListWindow : Window
    {
        private static readonly IBl s_bl = Factory.Get();

        #region Dependency Properties

        public BO.Config Configuration
        {
            get { return (BO.Config)GetValue(ConfigurationProperty); }
            set { SetValue(ConfigurationProperty, value); }
        }

        public static readonly DependencyProperty ConfigurationProperty =
            DependencyProperty.Register("Configuration", typeof(BO.Config), typeof(OrderListWindow), new PropertyMetadata(null));

        public IEnumerable<BO.OrderInList> OrderList
        {
            get => (IEnumerable<BO.OrderInList>)GetValue(OrderListProperty);
            set => SetValue(OrderListProperty, value);
        }

        public static readonly DependencyProperty OrderListProperty =
            DependencyProperty.Register(nameof(OrderList), typeof(IEnumerable<BO.OrderInList>), typeof(OrderListWindow));

        public BO.OrderStatus? SelectedOrderStatus
        {
            get => (BO.OrderStatus?)GetValue(SelectedOrderStatusProperty);
            set => SetValue(SelectedOrderStatusProperty, value);
        }

        public static readonly DependencyProperty SelectedOrderStatusProperty =
            DependencyProperty.Register(nameof(SelectedOrderStatus), typeof(BO.OrderStatus?), typeof(OrderListWindow),
                new PropertyMetadata(null, OnFilterChanged));

        #endregion

        public BO.OrderInList? SelectedOrder { get; set; }

        public OrderListWindow()
        {
            InitializeComponent();
            DataContext = this;

            try
            {
                Configuration = s_bl.Admin.GetConfig();
                s_bl.Admin.AddConfigObserver(ConfigObserver);
            }
            catch { }
        }

        public void ConfigObserver() => Dispatcher.Invoke(() => Configuration = s_bl.Admin.GetConfig());

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            LoadOrders();
            s_bl.Orders.AddObserver(LoadOrders);
        }

        private void Window_Closed(object sender, EventArgs e)
        {
            s_bl.Orders.RemoveObserver(LoadOrders);
            s_bl.Admin.RemoveConfigObserver(ConfigObserver);
        }

        private void LoadOrders() => Dispatcher.Invoke(() => ApplyFilter());

        private static void OnFilterChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is OrderListWindow window) window.ApplyFilter();
        }

        private void ApplyFilter()
        {
            try
            {
                if (Configuration == null) Configuration = s_bl.Admin.GetConfig();
                var allOrders = s_bl.Orders.ReadAll(Configuration.ManagerId);
                OrderList = SelectedOrderStatus == null ? allOrders : allOrders.Where(o => o.OrderStatus == SelectedOrderStatus);
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine(ex.Message); }
        }

        private void AddOrder_Click(object sender, RoutedEventArgs e)
        {
            if (Configuration != null) new OrderWindow(Configuration.ManagerId).ShowDialog();
        }

        private void OrdersGrid_DoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (Configuration != null && (sender as System.Windows.Controls.DataGrid)?.SelectedItem is BO.OrderInList selected)
            {
                var fullOrder = s_bl.Orders.GetOrder(Configuration.ManagerId, selected.OrderId);
                new OrderWindow(Configuration.ManagerId, fullOrder).ShowDialog();
            }
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (Configuration == null || SelectedOrder == null) return;
            var result = MessageBox.Show($"Confirm deletion: Order #{SelectedOrder.OrderId}?", "Confirmation", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (result == MessageBoxResult.Yes) s_bl.Orders.DeleteOrder(Configuration.ManagerId, SelectedOrder.OrderId);
        }

        private void Back_Click(object sender, RoutedEventArgs e) => this.Close();
    }
}