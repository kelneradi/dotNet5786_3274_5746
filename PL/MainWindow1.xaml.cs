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
        static readonly IBl s_bl = Factory.Get(); //Singleton BL instance
        private readonly int _userId;

        
        private readonly Helpers.ObserverMutex _clockMutex = new(); // Mutex for clock observer
        private readonly Helpers.ObserverMutex _configMutex = new();

        public MainWindow1(int userId)
        {
            InitializeComponent();
            _userId = userId;
            //this is a registeration for the event of dragging the window
            MouseDown += (s, e) =>
            {
                if (e.LeftButton == MouseButtonState.Pressed) DragMove();
            };
        }

        #region Dependency Properties 

        public DateTime CurrentTime // Binding for the current time (dependency property)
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
            DependencyProperty.Register("Configuration", typeof(BO.Config), typeof(MainWindow1)); // Binding for the configuration (dependency property)

        public bool IsSimulatorRunning 
        {
            get { return (bool)GetValue(IsSimulatorRunningProperty); }
            set { SetValue(IsSimulatorRunningProperty, value); }
        }
        public static readonly DependencyProperty IsSimulatorRunningProperty =
            DependencyProperty.Register("IsSimulatorRunning", typeof(bool), typeof(MainWindow1), new PropertyMetadata(false));// Binding for simulator state (dependency property)

        public int Interval
        {
            get { return (int)GetValue(IntervalProperty); }
            set { SetValue(IntervalProperty, value); }
        }
        public static readonly DependencyProperty IntervalProperty =
            DependencyProperty.Register("Interval", typeof(int), typeof(MainWindow1), new PropertyMetadata(1));

        #endregion

        #region Observers 

        private void ClockObserver()
        {                   
            if (_clockMutex.CheckAndSetLoadInProgressOrRestartRequired()) return;
            // Using Dispatcher to ensure UI thread access
            Dispatcher.BeginInvoke(async () =>
            {
                CurrentTime = s_bl.Admin.GetClock();
                if (await _clockMutex.UnsetLoadInProgressAndCheckRestartRequested())
                    ClockObserver();
            });
        }

        private void ConfigObserver()
        {
            if (_configMutex.CheckAndSetLoadInProgressOrRestartRequired()) return;

            Application.Current.Dispatcher.BeginInvoke(async () =>
            {
                Configuration = s_bl.Admin.GetConfig();
                if (await _configMutex.UnsetLoadInProgressAndCheckRestartRequested())
                    ConfigObserver();
            });
        }
        #endregion

        #region UI Handler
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
                    MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                    IsSimulatorRunning = false;
                }
            }
            else
            {
                try
                {
                    
                    await Task.Run(() => s_bl.Admin.StopSimulator());
                    IsSimulatorRunning = false;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }
        // Update configuration button click handler
        private void btnUpdateConfig_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                s_bl.Admin.SetConfig(Configuration);
                MessageBox.Show("Configuration updated successfully.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        // Clock forwarding button click handlers
        private void btnAddOneMinute_Click(object sender, RoutedEventArgs e) => SafeForwardClock(BO.TimeUnit.Minute);
        private void btnAddOneHour_Click(object sender, RoutedEventArgs e) => SafeForwardClock(BO.TimeUnit.Hour);
        private void btnAddOneDay_Click(object sender, RoutedEventArgs e) => SafeForwardClock(BO.TimeUnit.Day);
        private void btnAddOneMonth_Click(object sender, RoutedEventArgs e) => SafeForwardClock(BO.TimeUnit.Month);
        private void btnAddOneYear_Click(object sender, RoutedEventArgs e) => SafeForwardClock(BO.TimeUnit.Year);

        private void SafeForwardClock(BO.TimeUnit unit)
        {
            try { s_bl.Admin.ForwardClock(unit); }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Clock Error", MessageBoxButton.OK, MessageBoxImage.Warning); }
        }

        private void btnInitializeDataBase_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Initialize database?", "Confirm", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                try { s_bl.Admin.InitializeDB(); Configuration = s_bl.Admin.GetConfig(); }
                catch (Exception ex) { MessageBox.Show(ex.Message); }
            }
        }

        private void btnResetDataBase_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Delete ALL data?", "Danger", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
            {
                try { s_bl.Admin.ResetDB(); MessageBox.Show("Database cleared."); }
                catch (Exception ex) { MessageBox.Show(ex.Message); }
            }
        }
        //Orders and Couriers management buttons click handlers
        private void btnHandleOrders_Click(object sender, RoutedEventArgs e) => new Order.OrderListWindow(_userId).Show();
        private void btnHandleCouriers_Click(object sender, RoutedEventArgs e) => new Courier.CourierListWindow(_userId).Show();

        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            CurrentTime = s_bl.Admin.GetClock();
            Configuration = s_bl.Admin.GetConfig();
            s_bl.Admin.AddClockObserver(ClockObserver);
            s_bl.Admin.AddConfigObserver(ConfigObserver);
        }
        //closing window handler
        private void Window_Closed(object sender, EventArgs e)
        {
            if (IsSimulatorRunning) s_bl.Admin.StopSimulator();
            s_bl.Admin.RemoveClockObserver(ClockObserver);
            s_bl.Admin.RemoveConfigObserver(ConfigObserver);
        }
        /*private void btnMinimize_Click(object sender, RoutedEventArgs e)
        {
            this.WindowState = WindowState.Minimized;
        }*/
        private void Window_MouseDown(object sender, MouseButtonEventArgs e)
        {
            
            if (e.LeftButton == MouseButtonState.Pressed)
            {
                
                this.DragMove();// Enable window dragging
            }
        }
        private void btClose_Click(object sender, RoutedEventArgs e) => this.Close();

        #endregion
    }
}