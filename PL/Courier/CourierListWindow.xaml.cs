using BlApi;
using BO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace PL.Courier
{
    public partial class CourierListWindow : Window
    {
        // Admin ID for permission validation
        private readonly int _adminId;

        // BL access
        private static readonly IBl s_bl = Factory.Get();

        // DataGrid ItemsSource
        public IEnumerable<CourierInList> CourierList
        {
            get => (IEnumerable<CourierInList>)GetValue(CourierListProperty);
            set => SetValue(CourierListProperty, value);
        }

        public static readonly DependencyProperty CourierListProperty =
            DependencyProperty.Register(
                nameof(CourierList),
                typeof(IEnumerable<CourierInList>),
                typeof(CourierListWindow),
                new PropertyMetadata(null));

        // Constructor with adminId
        public CourierListWindow(int adminId)
        {
            InitializeComponent();
            _adminId = adminId;
        }

        // Load data and register observer
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            LoadCourierList();
            s_bl.Couriers.AddObserver(LoadCourierList);
        }

        // Read all couriers
        private void LoadCourierList()
        {
            var list = s_bl.Couriers.ReadAll(_adminId);

            if (cmbShippingTypeFilter.SelectedItem is ComboBoxItem item &&
                item.Tag is string tag &&
                Enum.TryParse<ShippingType>(tag, out var shippingType))
            {
                list = list.Where(c => c.ShippingType == shippingType);
            }

            CourierList = list;
        }




        // Remove observer
        private void Window_Closed(object sender, EventArgs e)
        {
            s_bl.Couriers.RemoveObserver(LoadCourierList);
        }

        // Open add courier window
        private void btnAddCourier_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                new CourierWindow(_adminId).ShowDialog(); // Add

                
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }


        private void CourierDataGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (SelectedCourier != null)
            {
                try
                {
                    new CourierWindow(_adminId, SelectedCourier.Id).ShowDialog();
                    
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }


        // Called when shipping type filter changes
        private void CmbShippingTypeFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            LoadCourierList();
        }

        // Delete courier by ID
        private void BtnDeleteCourier_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is int courierId)
            {
                try
                {
                    if (MessageBox.Show(
                        $"Delete courier {courierId}?",
                        "Confirm Delete",
                        MessageBoxButton.YesNo,
                        MessageBoxImage.Warning) == MessageBoxResult.Yes)
                    {
                        s_bl.Couriers.DeleteCourier(_adminId, courierId);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            
        }

        public BO.CourierInList? SelectedCourier { get; set; }


    }
}
