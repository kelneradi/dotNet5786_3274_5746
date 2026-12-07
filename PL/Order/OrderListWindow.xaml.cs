using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using BlApi;
using BO;
using System.Threading.Tasks;

namespace PL.Order
{
    /// <summary>
    /// Interaction logic for OrderListWindow.
    /// </summary>
    public partial class OrderListWindow : Window
    {
        private static readonly IBl s_bl = Factory.Get();
        private readonly int _adminId;
        private readonly Helpers.ObserverMutex _orderMutex = new();

        public BO.Config Configuration
        {
            get => (BO.Config)GetValue(ConfigurationProperty);
            set => SetValue(ConfigurationProperty, value);
        }
        public static readonly DependencyProperty ConfigurationProperty =
            DependencyProperty.Register(nameof(Configuration), typeof(BO.Config), typeof(OrderListWindow), new PropertyMetadata(null));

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
        public bool IsSimulatorRunning
        {
            get => (bool)GetValue(IsSimulatorRunningProperty);
            set => SetValue(IsSimulatorRunningProperty, value);
        }
        public static readonly DependencyProperty IsSimulatorRunningProperty =
            DependencyProperty.Register(nameof(IsSimulatorRunning), typeof(bool), typeof(OrderListWindow), new PropertyMetadata(false));


        public BO.OrderInList? SelectedOrder { get; set; }

        
        public OrderListWindow(int adminId)
        {
            InitializeComponent();

            
            if (adminId <= 0)
            {
                MessageBox.Show("Invalid session: No requester ID provided.", "Security Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                this.Close();
                return;
            }

            _adminId = adminId;

            SelectedOrderStatus = null; //becouse we want to show all orders at the begining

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
            ApplyFilter();

            s_bl.Orders.AddObserver(LoadOrders);
            s_bl.Admin.AddClockObserver(LoadOrders);//we add the clock observer to refresh the order list when time changes (for simulator)
        }

        private void Window_Closed(object sender, EventArgs e)
        {
            s_bl.Orders.RemoveObserver(LoadOrders);
            s_bl.Admin.RemoveConfigObserver(ConfigObserver);
            s_bl.Admin.RemoveClockObserver(LoadOrders);
        }

        private void LoadOrders()
        {
            if (_orderMutex.CheckAndSetLoadInProgressOrRestartRequired())
                return;

            Dispatcher.BeginInvoke(async () =>
            {
                try
                {
                    
                    IsSimulatorRunning = s_bl.Admin.IsSimulatorRunning();

                    ApplyFilter();
                }
                finally
                {
                    if (await _orderMutex.UnsetLoadInProgressAndCheckRestartRequested())
                        LoadOrders();
                }
            });
        }


        private static void OnFilterChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is OrderListWindow window) window.ApplyFilter();
        }

        private void ApplyFilter()
        {
            try
            {
                
                var allOrders = s_bl.Orders.ReadAll(_adminId);

                OrderList = SelectedOrderStatus == null
                    ? allOrders
                    : allOrders.Where(o => o.OrderStatus == SelectedOrderStatus).ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Filter Error: {ex.Message}", "System Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ResetFilter_Click(object sender, RoutedEventArgs e) => SelectedOrderStatus = null;


        #region Events
        private void AddOrder_Click(object sender, RoutedEventArgs e)
        {
            
            new OrderWindow(_adminId).ShowDialog();
        }

        private void OrdersGrid_DoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (SelectedOrder != null)
                new OrderWindow(_adminId, SelectedOrder.OrderId).ShowDialog();
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedOrder == null) return;

            var result = MessageBox.Show($"Confirm deletion of Order #{SelectedOrder.OrderId}?", "Confirmation", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    s_bl.Orders.DeleteOrder(_adminId, SelectedOrder.OrderId);
                }
                catch (Exception ex) { MessageBox.Show(ex.Message, "Deletion Error", MessageBoxButton.OK, MessageBoxImage.Error); }
            }
        }

        private void Back_Click(object sender, RoutedEventArgs e) => this.Close();

        private void Window_MouseDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (e.LeftButton == System.Windows.Input.MouseButtonState.Pressed) this.DragMove();
        }
        #endregion
    }
}