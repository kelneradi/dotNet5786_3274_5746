using BlApi;
using PL.Courier;
using PL.Delivery;
using PL.Order;
using System;
using System.ComponentModel;
using System.Linq; 
using System.Windows;
using System.Windows.Input;
using static PL.Enums;

namespace PL
{
    public partial class MainWindow : Window
    {
        static readonly IBl s_bl = Factory.Get();
        ListType selectedListType = ListType.None;

        public MainWindow()
        {
            InitializeComponent();
        }

        public DateTime CurrentTime
        {
            get { return (DateTime)GetValue(CurrentTimeProperty); }
            set { SetValue(CurrentTimeProperty, value); }
        }
        public static readonly DependencyProperty CurrentTimeProperty =
            DependencyProperty.Register("CurrentTime", typeof(DateTime), typeof(MainWindow));


        public BO.Config Configuration
        {
            get { return (BO.Config)GetValue(ConfigurationProperty); }
            set { SetValue(ConfigurationProperty, value); }
        }
        public static readonly DependencyProperty ConfigurationProperty =
            DependencyProperty.Register("Configuration", typeof(BO.Config), typeof(MainWindow), new PropertyMetadata(new BO.Config()));


        private void ClockObserver()
        {
            CurrentTime = s_bl.Admin.GetClock();
        }


        private void ConfigObserver()
        {
            Configuration = s_bl.Admin.GetConfig();
        }
        /// <summary>
        /// function that runs when the main window is loaded
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {

            CurrentTime = s_bl.Admin.GetClock();
            Configuration = s_bl.Admin.GetConfig();


            s_bl.Admin.AddClockObserver(ClockObserver);
            s_bl.Admin.AddConfigObserver(ConfigObserver);
        }


        private void btnAddOneMinute_Click(object sender, RoutedEventArgs e)
        {
            s_bl.Admin.ForwardClock(TimeSpan.FromMinutes(1));
        }
        private void btnAddOneHour_Click(object sender, RoutedEventArgs e)
        {
            s_bl.Admin.ForwardClock(TimeSpan.FromHours(1));
        }
        private void btnAddOneDay_Click(object sender, RoutedEventArgs e)
        {
            s_bl.Admin.ForwardClock(TimeSpan.FromDays(1));
        }
        private void btnAddOneMonth_Click(object sender, RoutedEventArgs e)
        {

            s_bl.Admin.ForwardClock(TimeSpan.FromDays(30));
        }
        private void btnAddOneYear_Click(object sender, RoutedEventArgs e)
        {

            s_bl.Admin.ForwardClock(TimeSpan.FromDays(365));
        }
        private void OnMainWindowClosed(object sender, EventArgs e)
        {
            s_bl.Admin.RemoveClockObserver(ClockObserver);
            s_bl.Admin.RemoveConfigObserver(ConfigObserver);
        }


        private void btnInitializeDataBase_Click(object sender, RoutedEventArgs e)
        {

            
            MessageBoxResult result = MessageBox.Show("Are you sure you want to initialize the database? This action will create initial data.",
                                                      "Confirm Initialization", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (result == MessageBoxResult.Yes)
            {

                CloseAllChildWindows();


                Mouse.OverrideCursor = Cursors.Wait;
                try
                {

                    s_bl.Admin.InitializeDB();
                   
                    MessageBox.Show("Database initialization completed successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    
                    MessageBox.Show($"Error initializing database: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                finally
                {

                    Mouse.OverrideCursor = null;
                }
            }
        }

        /// <summary>
        /// Closes all child windows of the main window.
        /// </summary>
        private void CloseAllChildWindows()
        {
            
            foreach (Window window in Application.Current.Windows.Cast<Window>().ToList())
            {

                if (window != this)
                {
                    window.Close();
                }
            }
        }

        private void btnResetDataBase_Click(object sender, RoutedEventArgs e)
        {

            
            MessageBoxResult result = MessageBox.Show("Are you sure you want to reset the database? This action will clear all data!",
                                                      "Confirm Reset", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (result == MessageBoxResult.Yes)
            {

                CloseAllChildWindows();


                Mouse.OverrideCursor = Cursors.Wait;
                try
                {

                    s_bl.Admin.ResetDB();
                    
                    MessageBox.Show("Database reset completed successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    
                    MessageBox.Show($"Error resetting database: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                finally
                {

                    Mouse.OverrideCursor = null;
                }
            }
        }

        private void btnUpdateConfig_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                s_bl.Admin.SetConfig(Configuration);
                
                MessageBox.Show("Configuration values updated successfully.", "Configuration Update", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                
                MessageBox.Show($"Error updating configuration: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnShowLists_Click(object sender, RoutedEventArgs e)
        {

            ListSelectionWindow selectionWindow = new ListSelectionWindow();
            selectionWindow.ShowDialog();
            switch (selectionWindow.SelectedListType)
            {
                case ListType.Deliveries:
                    try
                    {
                        new DeliveryListWindow().Show();
                    }
                    catch (Exception ex)
                    {
                        
                        MessageBox.Show($"Could not open Deliveries List: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                    break;

                case ListType.Orders:
                    try
                    {
                        
                        new OrderListWindow().Show();
                    }
                    catch (Exception ex)
                    {
                        
                        MessageBox.Show($"Could not open Orders List: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                    break;

                case ListType.Couriers:
                    try
                    {
                        new CourierListWindow().Show();
                    }
                    catch (Exception ex)
                    {
                        
                        MessageBox.Show($"Could not open Couriers List: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                    break;

                case ListType.None:

                    break;

                default:
                    
                    MessageBox.Show("Unexpected list selection value.", "System Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    break;
            }
        }
    }
}