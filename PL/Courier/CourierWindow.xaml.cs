using System;
using System.Windows;
using BO;
using BlApi;
using System.Windows.Input;
using System.Threading.Tasks;
using Helpers;

namespace PL.Courier
{
    public partial class CourierWindow : Window
    {
        static readonly IBl s_bl = Factory.Get();
        private readonly int _managerId;
        private readonly ObserverMutex _courierMutex = new();
        private Action? _courierObserver;
        private Action? _clockObserver;


        #region Dependency Properties
        public BO.Courier? CurrentCourier
        {
            get => (BO.Courier?)GetValue(CurrentCourierProperty);
            set => SetValue(CurrentCourierProperty, value);
        }
        public static readonly DependencyProperty CurrentCourierProperty =
            DependencyProperty.Register(nameof(CurrentCourier), typeof(BO.Courier), typeof(CourierWindow), new PropertyMetadata(null));
        public bool IsSimulatorRunning
        {
            get => (bool)GetValue(IsSimulatorRunningProperty);
            set => SetValue(IsSimulatorRunningProperty, value);
        }
        public static readonly DependencyProperty IsSimulatorRunningProperty =
            DependencyProperty.Register(nameof(IsSimulatorRunning), typeof(bool), typeof(CourierWindow), new PropertyMetadata(false));
        public string ButtonText
        {
            get => (string)GetValue(ButtonTextProperty);
            set => SetValue(ButtonTextProperty, value);
        }
        public static readonly DependencyProperty ButtonTextProperty =
            DependencyProperty.Register(nameof(ButtonText), typeof(string), typeof(CourierWindow));
        #endregion

        public CourierWindow(int managerId, int courierId = 0)
        {
            if (managerId <= 0)
            {
                MessageBox.Show("Security Error: Invalid Manager session.", "Error", MessageBoxButton.OK, MessageBoxImage.Hand);
                Close();
                return;
            }

            _managerId = managerId;
            ButtonText = courierId == 0 ? "Add" : "Update";
            InitializeComponent();

            try
            {
                if (courierId != 0) 
                {

                    var updated = s_bl.Couriers.Read(_managerId, courierId);

                    CurrentCourier = null;      // 🔴 Force reset
                    CurrentCourier = updated;   // 🟢 Force UI refresh

                    _courierObserver = () => LoadCourierData(courierId);
                    _clockObserver = () => LoadCourierData(courierId);

                    s_bl.Couriers.AddObserver(courierId, _courierObserver);
                    s_bl.Admin.AddClockObserver(_clockObserver);

                }
                else
                {
                    CurrentCourier = new BO.Courier
                    {
                        Active = true,
                        StartWork = DateTime.Now,
                        Role = UserRole.Courier,
                        ShippingType = ShippingType.Foot,
                        Password = "123",
                        Address = ""
                    };
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "System Error", MessageBoxButton.OK, MessageBoxImage.Error);
                Close();
            }
        }

        /// <summary>
        /// While we are loading data check if another update notification arrives. If so, restart the load after finishing the current one.
        /// </summary>
        /// <param name="id"></param>
        private void LoadCourierData(int id)
        {
            //chek if load is in progress or restart is required
            if (_courierMutex.CheckAndSetLoadInProgressOrRestartRequired())
                return;

            Dispatcher.BeginInvoke(async () =>
            {
                try
                {
                    
                    CurrentCourier = s_bl.Couriers.Read(_managerId, id);
                }
                finally
                {
                    
                    if (await _courierMutex.UnsetLoadInProgressAndCheckRestartRequested())
                        LoadCourierData(id);
                }
            });
        }

        private async void BtnAddUpdate_Click(object sender, RoutedEventArgs e)
        {
            if (CurrentCourier == null || CurrentCourier.Id <= 0 || string.IsNullOrWhiteSpace(CurrentCourier.FullName))
            {
                MessageBox.Show("Please fill in ID and Full Name correctly.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            Mouse.OverrideCursor = Cursors.Wait;

            try
            {
                if (ButtonText == "Add")
                {
                    await s_bl.Couriers.AddCourierAsync(_managerId, CurrentCourier);
                    MessageBox.Show("New courier successfully onboarded!", "Success");
                }
                else
                {
                    await s_bl.Couriers.UpdateCourierAsync(_managerId, CurrentCourier);
                    MessageBox.Show("Profile updated successfully.", "Success");
                }
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Logic Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                Mouse.OverrideCursor = null;
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e) => this.Close();

        private void Window_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
            {
                try { this.DragMove(); } catch { }
            }
        }

        protected override void OnClosed(EventArgs e)
        {
            base.OnClosed(e);
            if (CurrentCourier != null && _courierObserver != null)
                s_bl.Couriers.RemoveObserver(CurrentCourier.Id, _courierObserver);

            if (_clockObserver != null)
                s_bl.Admin.RemoveClockObserver(_clockObserver);
        }
    }
}