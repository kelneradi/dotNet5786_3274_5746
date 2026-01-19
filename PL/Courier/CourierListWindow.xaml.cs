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
    /// <summary>
    /// Interaction logic for CourierListWindow.xaml.
    /// Manages the courier fleet display, filtering, and basic actions.
    /// Implements the Observer pattern for real-time updates from BL.
    /// </summary>
    public partial class CourierListWindow : Window
    {
        private readonly int _adminId;
        private static readonly IBl s_bl = Factory.Get();
        private readonly Helpers.ObserverMutex _courierMutex = new();

        public CourierListWindow(int adminId)
        {
            InitializeComponent();
            /*//this is a registeration for the event of dragging the window
            MouseDown += (s, e) =>
            {
                if (e.LeftButton == MouseButtonState.Pressed) DragMove(); // Enable window dragging
            };*/


            if (adminId <= 0)
            {
                MessageBox.Show("Invalid session: No requester ID provided.", "Security Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                this.Close();
                return;
            }

            _adminId = adminId;
        }

        #region Dependency Properties

        // The main list bound to the DataGrid
        public IEnumerable<CourierInList> CourierList
        {
            get => (IEnumerable<CourierInList>)GetValue(CourierListProperty);
            set => SetValue(CourierListProperty, value);
        }
        public static readonly DependencyProperty CourierListProperty =
            DependencyProperty.Register(nameof(CourierList), typeof(IEnumerable<CourierInList>), typeof(CourierListWindow), new PropertyMetadata(null));

        // Filter 1: Vehicle Type (ShippingType Enum)
        public ShippingType? FilterType
        {
            get => (ShippingType?)GetValue(FilterTypeProperty);
            set => SetValue(FilterTypeProperty, value);
        }
        public static readonly DependencyProperty FilterTypeProperty =
            DependencyProperty.Register(nameof(FilterType), typeof(ShippingType?), typeof(CourierListWindow), new PropertyMetadata(null));

        // Filter 2: Active Status (Nullable bool to support "All", "Active", "Inactive")
        public bool? FilterIsActive
        {
            get => (bool?)GetValue(FilterIsActiveProperty);
            set => SetValue(FilterIsActiveProperty, value);
        }
        public static readonly DependencyProperty FilterIsActiveProperty =
            DependencyProperty.Register(nameof(FilterIsActive), typeof(bool?), typeof(CourierListWindow), new PropertyMetadata(null));

        // Holds the courier selected in the DataGrid for update/delete actions
        public CourierInList? SelectedCourier
        {
            get => (CourierInList?)GetValue(SelectedCourierProperty);
            set => SetValue(SelectedCourierProperty, value);
        }

        public static readonly DependencyProperty SelectedCourierProperty =
            DependencyProperty.Register(nameof(SelectedCourier), typeof(CourierInList), typeof(CourierListWindow), new PropertyMetadata(null));

        #endregion

        #region Initialization & Observer Logic

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            // Initial data load
            LoadCourierList();

            // Register this window as an observer to receive automatic updates from BL
            // This ensures the list refreshes if a courier is added or deleted elsewhere.
            s_bl.Couriers.AddObserver(LoadCourierList);
        }

        private void Window_Closed(object sender, EventArgs e)
        {
            // Unregister observer to prevent memory leaks and background crashes
            s_bl.Couriers.RemoveObserver(LoadCourierList);
        }

        /// <summary>
        /// Core logic for fetching and filtering the courier list.
        /// Applies multiple filters (Vehicle Type & Active Status) simultaneously.
        /// </summary>
        private void LoadCourierList()
        {
            
            if (_courierMutex.CheckAndSetLoadInProgressOrRestartRequired())
                return;

            Application.Current.Dispatcher.BeginInvoke(async () =>
            {
                try
                {
                    
                    var list = s_bl.Couriers.ReadAll(_adminId);

                    
                    if (FilterType != null) list = list.Where(c => c.ShippingType == FilterType);
                    if (FilterIsActive != null) list = list.Where(c => c.Active == FilterIsActive);

                    CourierList = list.ToList();
                }
                catch (Exception ex)
                {
                   
                }
                finally
                {
                   
                    if (await _courierMutex.UnsetLoadInProgressAndCheckRestartRequested())
                        LoadCourierList();
                }
            });
        }

        #endregion

        #region UI Event Handlers

        /// <summary>
        /// Unified handler for both ComboBox filters.
        /// </summary>
        private void CmbFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // Special handling for the Active Status ComboBox which uses Tags for bool? values
            if (sender is ComboBox cb && cb.SelectedItem is ComboBoxItem item)
            {
                if (item.Tag == null)
                    FilterIsActive = null;
                else
                {
                    
                    if (bool.TryParse(item.Tag.ToString(), out bool result))
                        FilterIsActive = result;
                }
            }

            // Refresh the list with the new filter settings
            LoadCourierList();
        }

        /// <summary>
        /// Resets all filters and shows the full fleet list.
        /// </summary>
        private void btnResetFilter_Click(object sender, RoutedEventArgs e)
        {
            FilterType = null;
            FilterIsActive = null;
            LoadCourierList();
        }

        private void btnAddCourier_Click(object sender, RoutedEventArgs e)
        {
            // Opens the individual courier window in "Add Mode"
            new CourierWindow(_adminId).ShowDialog();
        }

        private void CourierDataGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            
            if (sender is DataGrid grid && grid.SelectedItem is CourierInList courier)
            {
                new CourierWindow(_adminId, courier.Id).ShowDialog();
            }
        }

      
        private void Window_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
            {
                DragMove();
            }
        }

        private void BtnDeleteCourier_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is int courierId)
            {
                var result = MessageBox.Show($"Are you sure you want to delete Courier {courierId}?",
                                           "Confirm Delete", MessageBoxButton.YesNo, MessageBoxImage.Warning);

                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        s_bl.Couriers.DeleteCourier(_adminId, courierId);
                        
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message, "Deletion Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }
       

        /// <summary>
        /// Navigates back to the Admin Management Console.
        /// </summary>
        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        #endregion
    }
}