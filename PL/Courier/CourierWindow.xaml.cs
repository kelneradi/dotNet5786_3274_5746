using BlApi;
using System.Windows;
using BO;

namespace PL.Courier
{
    public partial class CourierWindow : Window
    {
        static readonly IBl s_bl = Factory.Get();
        private readonly int _managerId;

        #region Dependency Properties
        public BO.Courier? CurrentCourier
        {
            get => (BO.Courier?)GetValue(CurrentCourierProperty);
            set => SetValue(CurrentCourierProperty, value);
        }
        public static readonly DependencyProperty CurrentCourierProperty =
            DependencyProperty.Register(nameof(CurrentCourier), typeof(BO.Courier), typeof(CourierWindow), new PropertyMetadata(null));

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
            _managerId = managerId;
            ButtonText = courierId == 0 ? "Add" : "Update";
            InitializeComponent();

            try
            {
                if (courierId != 0)
                {
                    CurrentCourier = s_bl.Couriers.Read(managerId, courierId);
                }
                else
                {
                    CurrentCourier = new BO.Courier
                    {
                        Active = true,
                        StartWork = DateTime.Now,
                        Role = UserRole.Courier,
                        ShippingType = ShippingType.Foot,
                        Password = "123" // Default password for new couriers
                    };
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "System Error", MessageBoxButton.OK, MessageBoxImage.Error);
                Close();
            }
        }

        private async void BtnAddUpdate_Click(object sender, RoutedEventArgs e)
        {
            // Basic UI Validation
            if (CurrentCourier == null || CurrentCourier.Id <= 0 || string.IsNullOrWhiteSpace(CurrentCourier.FullName))
            {
                MessageBox.Show("Please fill in ID and Full Name correctly.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                if (ButtonText == "Add")
                {
                    await s_bl.Couriers.AddCourier(_managerId, CurrentCourier);
                    MessageBox.Show("New courier successfully onboarded!", "Success");
                }
                else
                {
                    await s_bl.Couriers.UpdateCourier(_managerId, CurrentCourier);
                    MessageBox.Show("Profile updated successfully.", "Success");
                }
                this.Close();
            }
            catch (Exception ex)
            {
                // Catching logic exceptions (e.g., ID already exists)
                MessageBox.Show(ex.Message, "Logic Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e) => this.Close();

        /// <summary>
        /// Allows the user to drag the window from any point on the main border.
        /// Necessary because WindowStyle is set to 'None'.
        /// </summary>
        private void Window_MouseDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (e.LeftButton == System.Windows.Input.MouseButtonState.Pressed)
            {
                try
                {
                    this.DragMove();
                }
                catch (Exception)
                {
                   
                }
            }
        }
    }
}