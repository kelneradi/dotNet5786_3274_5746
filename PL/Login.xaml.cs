using BlApi;
using PL.Courier;
using System;
using System.Linq; 
using System.Windows;
using System.Windows.Input;

namespace PL
{
    /// <summary>
    /// Interaction logic for Login.xaml
    /// </summary>
    public partial class Login : Window
    {
       
        static readonly IBl s_bl = Factory.Get();

        
        public BO.Config Configuration
        {
            get { return (BO.Config)GetValue(ConfigurationProperty); }
            set { SetValue(ConfigurationProperty, value); }
        }

        public static readonly DependencyProperty ConfigurationProperty =
            DependencyProperty.Register("Configuration", typeof(BO.Config), typeof(Login), new PropertyMetadata(null));

        
        public int enteredId { get; set; }
        public string enteredPassword { get; set; }

        public Login()
        {
            InitializeComponent();
            LoadSystemData();

            
            MouseDown += (s, e) =>
            {
                if (e.LeftButton == MouseButtonState.Pressed) DragMove();
            };
        }

        private void LoadSystemData()
        {
            try
            {
                Configuration = s_bl.Admin.GetConfig();

                if (Configuration == null)
                {
                    s_bl.Admin.InitializeDB();
                    Configuration = s_bl.Admin.GetConfig();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Initialization Error: {ex.Message}", "Database Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            
            enteredPassword = txtPassword.Password;

            
            string idStr = enteredId.ToString().PadLeft(9, '0');
            if (!IsIsraeliValidId(idStr))
            {
                MessageBox.Show("The ID entered is not a valid Israeli ID.", "Input Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            try
            {
               
                BO.UserRole theUser = s_bl.Couriers.Login(enteredId, enteredPassword);

                
                if (theUser == BO.UserRole.Manager)
                {
                    new MainWindow1(enteredId).Show();
                    this.Close();
                }
                else if (theUser == BO.UserRole.Courier)
                {
                    new CourierMainWindow(enteredId).Show();
                    this.Close();
                }
                else
                {
                    MessageBox.Show("User role not recognized.", "Login Failed", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
            catch (Exception ex)
            {
               
                MessageBox.Show($"Login Error: {ex.Message}", "Login Failed", MessageBoxButton.OK, MessageBoxImage.Hand);
            }
        }

        internal static bool IsIsraeliValidId(string id)
        {
            string cleaned = new string(id.Where(char.IsDigit).ToArray());
            if (string.IsNullOrEmpty(cleaned) || cleaned.Length > 9) return false;

            cleaned = cleaned.PadLeft(9, '0');

            int sum = 0;
            for (int i = 0; i < 9; i++)
            {
                int digit = cleaned[i] - '0';
                int factor = (i % 2 == 0) ? 1 : 2;
                int res = digit * factor;
                sum += res > 9 ? res - 9 : res;
            }
            return sum % 10 == 0;
        }

        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
    }
}