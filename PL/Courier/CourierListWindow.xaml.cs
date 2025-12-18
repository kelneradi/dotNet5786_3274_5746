using BlApi;
using BO;
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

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

       
        public CourierListWindow()
        {
            InitializeComponent();
        }

        
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            LoadCourierList();
            s_bl.Couriers.AddObserver(LoadCourierList);
        }

        
        private void LoadCourierList()
        {
            Dispatcher.Invoke(() =>
            {
                CourierList = s_bl.Couriers.ReadAll(0);
            });
        }

        
        private void Window_Closed(object sender, EventArgs e)
        {
            s_bl.Couriers.RemoveObserver(LoadCourierList);
        }
        private void btnAddCourier_Click(object sender, RoutedEventArgs e)
        {
            new CourierWindow().ShowDialog();
        }
        private void CourierDataGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            
            if (sender is DataGrid dg && dg.SelectedItem is CourierInList selectedCourier)
            {
                try
                {
                    
                    int courierId = selectedCourier.Id;

                   
                    
                    new CourierWindow(courierId).Show();
                }
                catch (Exception ex)
                {
                    
                    MessageBox.Show($"Error opening courier details: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
    }
}
