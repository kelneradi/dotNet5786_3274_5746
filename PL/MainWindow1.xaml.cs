using BlApi;
using PL.Courier;
using PL.Order;
using System;
using System.Windows;
using System.Windows.Input;
using static PL.Enums;


namespace PL
{
    public partial class MainWindow1 : Window
    {
        static readonly IBl s_bl = Factory.Get();
        int userId;

        public MainWindow1(int userId)
        {
            InitializeComponent();
            this.userId = userId;
        }
        public DateTime CurrentTime
        {
            get { return (DateTime)GetValue(CurrentTimeProperty); }
            set { SetValue(CurrentTimeProperty, value); }
        }
        public static readonly DependencyProperty CurrentTimeProperty =
            DependencyProperty.Register("CurrentTime", typeof(DateTime), typeof(MainWindow1));


        public BO.Config Configuration
        {
            get { return (BO.Config)GetValue(ConfigurationProperty); }
            set { SetValue(ConfigurationProperty, value); }
        }
        public static readonly DependencyProperty ConfigurationProperty =
            DependencyProperty.Register("Configuration", typeof(BO.Config), typeof(MainWindow1), new PropertyMetadata(new BO.Config()));


        public void ClockObserver()
        {

            CurrentTime = s_bl.Admin.GetClock();
        }


        public void ConfigObserver()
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
            s_bl.Admin.ForwardClock(BO.TimeUnit.Minute);
        }

        private void btnAddOneHour_Click(object sender, RoutedEventArgs e)
        {
            s_bl.Admin.ForwardClock(BO.TimeUnit.Hour);
        }

        private void btnAddOneDay_Click(object sender, RoutedEventArgs e)
        {
            s_bl.Admin.ForwardClock(BO.TimeUnit.Day);
        }

        private void btnAddOneMonth_Click(object sender, RoutedEventArgs e)
        {
            s_bl.Admin.ForwardClock(BO.TimeUnit.Month);
        }

        private void btnAddOneYear_Click(object sender, RoutedEventArgs e)
        {
            s_bl.Admin.ForwardClock(BO.TimeUnit.Year);
        }


        private void Window_Closed(object sender, EventArgs e)
        {
            s_bl.Admin.RemoveClockObserver(ClockObserver);
            s_bl.Admin.RemoveConfigObserver(ConfigObserver);
        }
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
                    ConfigObserver();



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
        private void btnHandleOrders_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                new OrderListWindow().Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Could not open Orders List: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnHandleCouriers_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                new CourierListWindow(Configuration.ManagerId).Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Could not open Couriers List: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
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
    }
}