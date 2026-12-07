using BlApi;
using BO;
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Input;

namespace PL.Order
{
    /// <summary>
    /// Window for couriers to view and select available orders.
    /// Implements real-time updates via the Observer pattern.
    /// </summary>
    public partial class OpenOrdersWindow : Window
    {
        private static readonly IBl s_bl = Factory.Get();
        private readonly int _askerId;
        private readonly int _courierId;
        private readonly Helpers.ObserverMutex _ordersMutex = new();
        /// <summary>
        /// List of orders currently available for pick-up.
        /// </summary>
        public IEnumerable<BO.OpenOrderInList> OpenOrders
        {
            get => (IEnumerable<BO.OpenOrderInList>)GetValue(OpenOrdersProperty);
            set => SetValue(OpenOrdersProperty, value);
        }
        public static readonly DependencyProperty OpenOrdersProperty =
            DependencyProperty.Register(nameof(OpenOrders), typeof(IEnumerable<BO.OpenOrderInList>), typeof(OpenOrdersWindow));

        /// <summary>
        /// The currently selected order in the DataGrid.
        /// </summary>
        public BO.OpenOrderInList? SelectedOrder { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenOrdersWindow"/> class.
        /// </summary>
        public OpenOrdersWindow(int askerId, int courierId)
        {
            InitializeComponent();
            _askerId = askerId;
            _courierId = courierId;


            _ordersObserver = LoadOrders;
            s_bl.Orders.AddObserver(_ordersObserver);
            LoadOrders();

        }


        /// <summary>
        /// Fetches the latest available orders from the Business Logic layer.
        /// </summary>
        private void LoadOrders()
        {
            
            if (_ordersMutex.CheckAndSetLoadInProgressOrRestartRequired())
                return;

            
            int asker = _askerId;
            int courier = _courierId;

            Task.Run(async () =>
            {
                try
                {
                    
                    var result = s_bl.Orders.GetOpenOrdersForCourier(asker, courier, null, null);

                    
                    Dispatcher.Invoke(() =>
                    {
                        OpenOrders = result;
                    });
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Error loading orders: {ex.Message}");
                    
                    Dispatcher.Invoke(() => MessageBox.Show($"שגיאה בטעינה: {ex.Message}"));
                }
                finally
                {
                    
                    if (await _ordersMutex.UnsetLoadInProgressAndCheckRestartRequested())
                    {
                        Dispatcher.Invoke(LoadOrders);
                    }
                }
            });
        }

        /// <summary>
        /// Handles the order picking process by a courier.
        /// Fixes NullReferenceException by capturing ID before collection refresh.
        /// </summary>
        private async void BtnPick_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedOrder == null) return;

            int savedOrderId = SelectedOrder.OrderId;
            Mouse.OverrideCursor = Cursors.Wait; 

            try
            {
                
                await s_bl.Orders.SelectOrderForDelivery(_askerId, _courierId, savedOrderId);

                MessageBox.Show($"Order #{savedOrderId} assigned to you successfully.",
                                "Success",
                                MessageBoxButton.OK,
                                MessageBoxImage.Information);

                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Assignment Failed", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                Mouse.OverrideCursor = null;
            }
        }
        private void Window_MouseDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (e.LeftButton == System.Windows.Input.MouseButtonState.Pressed) DragMove();
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e) => this.Close();


        private Action? _ordersObserver;
        protected override void OnClosed(EventArgs e)
        {
            base.OnClosed(e);
            if (_ordersObserver != null)
                s_bl.Orders.RemoveObserver(_ordersObserver);
        }
    }
}