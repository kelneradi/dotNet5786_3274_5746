using System;
using System.Collections.Generic;
using System.Windows;
using BlApi;

namespace PL.Order
{
    public partial class OrderListWindow : Window
    {
        // BL access point (singleton factory)
        static readonly IBl s_bl = Factory.Get();

        // DP list used as ItemsSource for the DataGrid
        public IEnumerable<BO.OrderInList> OrderList
        {
            get => (IEnumerable<BO.OrderInList>)GetValue(OrderListProperty);
            set => SetValue(OrderListProperty, value);
        }

        public static readonly DependencyProperty OrderListProperty =
            DependencyProperty.Register(
                "OrderList",
                typeof(IEnumerable<BO.OrderInList>),
                typeof(OrderListWindow),
                new PropertyMetadata(null));

        // Constructor: initializes UI components
        public OrderListWindow()
        {
            InitializeComponent();
        }

        // Loaded event: loads data and registers list observer
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            LoadOrderList();
            s_bl.Orders.AddObserver(LoadOrderList);
        }

        // Loads the list from BL and refreshes the DataGrid binding
        private void LoadOrderList()
        {
            Dispatcher.Invoke(() =>
            {
                OrderList = s_bl.Orders.ReadAll(0);
            });
        }

        /// Removes the observer when the window is closed.
        private void Window_Closed(object sender, EventArgs e)
        {
            s_bl.Orders.RemoveObserver(LoadOrderList);
        }
        

    }
}
