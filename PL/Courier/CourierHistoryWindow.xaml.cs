using BlApi;
using BO;
using PL.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;

namespace PL.Courier
{
    public partial class CourierHistoryWindow : Window
    {
        private static readonly IBl s_bl = Factory.Get();
        private readonly int _currentAskerId;
        private readonly int _viewedCourierId;
        private readonly ObserverMutex _historyMutex = new();

        #region Dependency Properties
        public IEnumerable<BO.ClosedDeliveryInList> ClosedDeliveryList
        {
            get => (IEnumerable<BO.ClosedDeliveryInList>)GetValue(ClosedDeliveryListProperty);
            set => SetValue(ClosedDeliveryListProperty, value);
        }
        public static readonly DependencyProperty ClosedDeliveryListProperty =
            DependencyProperty.Register(nameof(ClosedDeliveryList), typeof(IEnumerable<BO.ClosedDeliveryInList>), typeof(CourierHistoryWindow));

        public OrderType? SelectedOrderType
        {
            get => (OrderType?)GetValue(SelectedOrderTypeProperty);
            set => SetValue(SelectedOrderTypeProperty, value);
        }
        public static readonly DependencyProperty SelectedOrderTypeProperty =
            DependencyProperty.Register(nameof(SelectedOrderType), typeof(OrderType?), typeof(CourierHistoryWindow),
                new PropertyMetadata(null, (d, e) => ((CourierHistoryWindow)d).LoadData()));

        public ClosedDeliverySortBy? SelectedSortBy
        {
            get => (ClosedDeliverySortBy?)GetValue(SelectedSortByProperty);
            set => SetValue(SelectedSortByProperty, value);
        }
        public static readonly DependencyProperty SelectedSortByProperty =
            DependencyProperty.Register(nameof(SelectedSortBy), typeof(ClosedDeliverySortBy?), typeof(CourierHistoryWindow),
                new PropertyMetadata(null, (d, e) => ((CourierHistoryWindow)d).LoadData()));

        public IEnumerable<OrderType> OrderTypes => Enum.GetValues(typeof(OrderType)).Cast<OrderType>();
        public IEnumerable<ClosedDeliverySortBy> SortOptions => Enum.GetValues(typeof(ClosedDeliverySortBy)).Cast<ClosedDeliverySortBy>();
        #endregion

        public CourierHistoryWindow(int askerId, int courierId)
        {
            InitializeComponent();
            _currentAskerId = askerId;
            _viewedCourierId = courierId;
            LoadData();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e) => s_bl.Orders.AddObserver(LoadData);
        private void Window_Closed(object sender, EventArgs e) => s_bl.Orders.RemoveObserver(LoadData);

        private void LoadData()
        {
            
            if (_historyMutex.CheckAndSetLoadInProgressOrRestartRequired())
                return;

            
            Dispatcher.BeginInvoke(async () =>
            {
                try
                {
                    
                    ClosedDeliveryList = await Task.Run(() => s_bl.Orders.GetClosedDeliveriesForCourier(
                        _currentAskerId, _viewedCourierId, SelectedOrderType, SelectedSortBy));
                }
                catch (Exception)
                {
                    
                }
                finally
                {
                    
                    if (await _historyMutex.UnsetLoadInProgressAndCheckRestartRequested())
                        LoadData();
                }
            });
        }

        private void Window_MouseDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (e.LeftButton == System.Windows.Input.MouseButtonState.Pressed) DragMove();
        }

        private void Close_Click(object sender, RoutedEventArgs e) => this.Close();

        private void BtnReset_Click(object sender, RoutedEventArgs e)
        {
            SelectedOrderType = null;
            SelectedSortBy = null;
        }
    }
}