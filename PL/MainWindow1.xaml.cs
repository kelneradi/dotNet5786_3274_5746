using BlApi;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace PL
{
    /// <summary>
    /// Interaction logic for MainWindow1.xaml
    /// Primary dashboard for system administrators.
    /// </summary>
    public partial class MainWindow1 : Window
    {
        // Access point to the Business Logic layer
        static readonly IBl s_bl = Factory.Get();
        private readonly int _userId;

        public MainWindow1(int userId)
        {
            InitializeComponent(); 
            _userId = userId;
        }

        #region Dependency Properties
        // Bound to the digital clock display in UI
        public DateTime CurrentTime
        {
            get { return (DateTime)GetValue(CurrentTimeProperty); }
            set { SetValue(CurrentTimeProperty, value); }
        }
        public static readonly DependencyProperty CurrentTimeProperty =
            DependencyProperty.Register("CurrentTime", typeof(DateTime), typeof(MainWindow1));

        // Holds current system configuration settings
        public BO.Config Configuration
        {
            get { return (BO.Config)GetValue(ConfigurationProperty); }
            set { SetValue(ConfigurationProperty, value); }
        }
        public static readonly DependencyProperty ConfigurationProperty =
            DependencyProperty.Register("Configuration", typeof(BO.Config), typeof(MainWindow1));
        #endregion

        #region Observers
        // Called by BL when the system clock changes
        private void ClockObserver() => CurrentTime = s_bl.Admin.GetClock();

        // Called by BL when configuration settings are updated
        private void ConfigObserver() => Configuration = s_bl.Admin.GetConfig();
        #endregion

        #region Window Life Cycle
        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                // Immediate data fetch upon window opening
                CurrentTime = s_bl.Admin.GetClock();
                Configuration = s_bl.Admin.GetConfig();

                // Register methods to receive real-time updates from BL
                s_bl.Admin.AddClockObserver(ClockObserver);
                s_bl.Admin.AddConfigObserver(ConfigObserver);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Initialization Error: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Window_Closed(object sender, EventArgs e)
        {
            // Crucial: Unregister observers to prevent memory leaks and crashes
            s_bl.Admin.RemoveClockObserver(ClockObserver);
            s_bl.Admin.RemoveConfigObserver(ConfigObserver);
        }
        #endregion

        #region UI Handlers
        private void btnUpdateConfig_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                s_bl.Admin.SetConfig(Configuration);
                MessageBox.Show("System configuration updated successfully.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Update Failed: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Clock Forwarding Methods
        private void btnAddOneMinute_Click(object sender, RoutedEventArgs e) => SafeForwardClock(BO.TimeUnit.Minute);
        private void btnAddOneHour_Click(object sender, RoutedEventArgs e) => SafeForwardClock(BO.TimeUnit.Hour);
        private void btnAddOneDay_Click(object sender, RoutedEventArgs e) => SafeForwardClock(BO.TimeUnit.Day);
        private void btnAddOneMonth_Click(object sender, RoutedEventArgs e) => SafeForwardClock(BO.TimeUnit.Month);
        private void btnAddOneYear_Click(object sender, RoutedEventArgs e) => SafeForwardClock(BO.TimeUnit.Year);

        /// <summary>
        /// Executes clock forwarding while capturing potential BL exceptions.
        /// </summary>
        private void SafeForwardClock(BO.TimeUnit unit)
        {
            try { s_bl.Admin.ForwardClock(unit); }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Clock Error", MessageBoxButton.OK, MessageBoxImage.Warning); }
        }

        private void btnInitializeDataBase_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Initialize database with sample data?", "Confirm", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                Mouse.OverrideCursor = Cursors.Wait;
                try
                {
                    s_bl.Admin.InitializeDB();
                    ConfigObserver(); // Refresh UI values
                    MessageBox.Show("Database initialized.");
                }
                catch (Exception ex) { MessageBox.Show(ex.Message); }
                finally { Mouse.OverrideCursor = null; }
            }
        }

        private void btnResetDataBase_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("WARNING: This will delete ALL data. Proceed?", "Danger", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
            {
                try { s_bl.Admin.ResetDB(); MessageBox.Show("Database cleared."); }
                catch (Exception ex) { MessageBox.Show(ex.Message); }
            }
        }
        private void btnStartSimulator_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!int.TryParse(txtSimulatorInterval.Text, out int interval) || interval <= 0)
                    throw new Exception("Interval must be a positive number.");

                s_bl.Admin.StartSimulator(interval);
                MessageBox.Show("Simulator started.", "Simulator",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Simulator Error",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void btnStopSimulator_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                s_bl.Admin.StopSimulator();
                MessageBox.Show("Simulator stopped.", "Simulator",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Simulator Error",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }


        private void btnHandleOrders_Click(object sender, RoutedEventArgs e) => new Order.OrderListWindow().Show();
        private void btnHandleCouriers_Click(object sender, RoutedEventArgs e) => new Courier.CourierListWindow(Configuration.ManagerId).Show();
        private void btClose_Click(object sender, RoutedEventArgs e) => Close();
        #endregion
    }
}