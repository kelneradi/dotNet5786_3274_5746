using System;
using System.Collections.Generic;
using System.Windows;
using BlApi;

namespace PL.Courier
{
    public partial class CourierListWindow : Window
    {
        // BL access point
        static readonly IBl s_bl = Factory.Get();

        // DP list used as ItemsSource for the DataGrid
        public IEnumerable<BO.CourierInList> CourierList
        {
            get => (IEnumerable<BO.CourierInList>)GetValue(CourierListProperty);
            set => SetValue(CourierListProperty, value);
        }

        public static readonly DependencyProperty CourierListProperty =
            DependencyProperty.Register(
                "CourierList",
                typeof(IEnumerable<BO.CourierInList>),
                typeof(CourierListWindow),
                new PropertyMetadata(null));

        // Constructor: initializes UI components
        public CourierListWindow()
        {
            InitializeComponent();
        }

        // Loaded event: loads data and registers list observer
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            LoadCourierList();
            s_bl.Couriers.AddObserver(LoadCourierList);
        }

        // Loads the list from BL and refreshes the DataGrid binding
        private void LoadCourierList()
        {
            Dispatcher.Invoke(() =>
            {
                CourierList = s_bl.Couriers.ReadAll(0);
            });
        }

        // Closed event: unregisters observer to avoid memory leaks
        private void Window_Closed(object sender, EventArgs e)
        {
            s_bl.Couriers.RemoveObserver(LoadCourierList);
        }
    }
}
