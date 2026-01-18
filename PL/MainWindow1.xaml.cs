using BlApi;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using System.Threading.Tasks;
using Helpers;

namespace PL
{
    public partial class MainWindow1 : Window
    {
        // Access point to the Business Logic layer
        static readonly IBl s_bl = Factory.Get();
        private readonly int _userId;

        // Mutexes for synchronizing observer updates
        private readonly Helpers.ObserverMutex _clockMutex = new();
        private readonly Helpers.ObserverMutex _configMutex = new();
        // Constructor
        public MainWindow1(int userId)
        {
            InitializeComponent();
            _userId = userId;
            //this is a registeration for the event of dragging the window
            MouseDown += (s, e) =>
            {
                if (e.LeftButton == MouseButtonState.Pressed) DragMove(); // Enable window dragging
            };
        }

        #region Dependency Properties
        public DateTime CurrentTime // System clock time
        {
            get { return (DateTime)GetValue(CurrentTimeProperty); }
            set { SetValue(CurrentTimeProperty, value); }
        }
        public static readonly DependencyProperty CurrentTimeProperty =
            DependencyProperty.Register("CurrentTime", typeof(DateTime), typeof(MainWindow1));

        public BO.Config Configuration // System configuration settings
        {
            get { return (BO.Config)GetValue(ConfigurationProperty); }
            set { SetValue(ConfigurationProperty, value); }
        }
        public static readonly DependencyProperty ConfigurationProperty =
            DependencyProperty.Register("Configuration", typeof(BO.Config), typeof(MainWindow1));
        //Flag indicating if the simulator is running
        public bool IsSimulatorRunning
        {
            get { return (bool)GetValue(IsSimulatorRunningProperty); }
            set { SetValue(IsSimulatorRunningProperty, value); }
        }
        public static readonly DependencyProperty IsSimulatorRunningProperty =
            DependencyProperty.Register("IsSimulatorRunning", typeof(bool), typeof(MainWindow1), new PropertyMetadata(false));

        
        public int Interval // Simulator interval in seconds
        {
            get { return (int)GetValue(IntervalProperty); }
            set { SetValue(IntervalProperty, value); }
        }
        public static readonly DependencyProperty IntervalProperty =
            DependencyProperty.Register("Interval", typeof(int), typeof(MainWindow1), new PropertyMetadata(1));
        #endregion

        #region Observers

        // Called by BL when the system clock changes
        private void ClockObserver()
        {
            #region Stage 7 (for multithreading)
            if (_clockMutex.CheckAndSetLoadInProgressOrRestartRequired())
                return;

            Dispatcher.BeginInvoke(async () =>
            {
                // The actual work to be done on the UI thread
                CurrentTime = s_bl.Admin.GetClock();

                // After completing the work, check if a restart was requested
                if (await _clockMutex.UnsetLoadInProgressAndCheckRestartRequested())
                    ClockObserver();
            });
            #endregion
        }

        // Called by BL when configuration settings are updated
        private void ConfigObserver()
        {
            #region Stage 7 (for multithreading)
            
            if (_configMutex.CheckAndSetLoadInProgressOrRestartRequired())
                return;

            Application.Current.Dispatcher.BeginInvoke(async () => 
            {
                Configuration = s_bl.Admin.GetConfig();

                
                if (await _configMutex.UnsetLoadInProgressAndCheckRestartRequested())
                    ConfigObserver();
            });
            #endregion
        }
        #endregion

        #region Window Life Cycle
        private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                CurrentTime = await Task.Run(() => s_bl.Admin.GetClock());
                Configuration = await Task.Run(() => s_bl.Admin.GetConfig());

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

        private void SafeForwardClock(BO.TimeUnit unit)
        {
            try { s_bl.Admin.ForwardClock(unit); }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Clock Error", MessageBoxButton.OK, MessageBoxImage.Warning); }
        }

        private void btnAddOneMinute_Click(object sender, RoutedEventArgs e) => SafeForwardClock(BO.TimeUnit.Minute);
        private void btnAddOneHour_Click(object sender, RoutedEventArgs e) => SafeForwardClock(BO.TimeUnit.Hour);
        private void btnAddOneDay_Click(object sender, RoutedEventArgs e) => SafeForwardClock(BO.TimeUnit.Day);
        private void btnAddOneMonth_Click(object sender, RoutedEventArgs e) => SafeForwardClock(BO.TimeUnit.Month);
        private void btnAddOneYear_Click(object sender, RoutedEventArgs e) => SafeForwardClock(BO.TimeUnit.Year);

        private void btnInitializeDataBase_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Initialize database with sample data?", "Confirm", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                Mouse.OverrideCursor = Cursors.Wait;
                try
                {
                    s_bl.Admin.InitializeDB();
                    Configuration = s_bl.Admin.GetConfig();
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

        private void btnHandleOrders_Click(object sender, RoutedEventArgs e) => new Order.OrderListWindow(_userId).Show();

        private void btnHandleCouriers_Click(object sender, RoutedEventArgs e)
        {
            int idToSend = (Configuration != null && Configuration.ManagerId > 0) ? Configuration.ManagerId : _userId;
            new Courier.CourierListWindow(idToSend).Show();
        }
        private async void btnSimulator_Click(object sender, RoutedEventArgs e)
        {
            if (!IsSimulatorRunning) 
            {
                try
                {
                    IsSimulatorRunning = true; 
                    s_bl.Admin.StartSimulator(Interval);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                    IsSimulatorRunning = false;
                }
            }
            else 
            {
                try
                {
                    s_bl.Admin.StopSimulator();

                    await Task.Run(() => s_bl.Admin.StopSimulator());

                    IsSimulatorRunning = false; 
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }
        private void Window_MouseDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (e.LeftButton == System.Windows.Input.MouseButtonState.Pressed) this.DragMove();
        }
        private void btClose_Click(object sender, RoutedEventArgs e)
        {
            if (IsSimulatorRunning)
            {
                s_bl.Admin.StopSimulator();
            }
            s_bl.Admin.RemoveClockObserver(ClockObserver);
            Close();
        }
        #endregion

       
    }
}