using BlApi;
using PL.Courier;
using System;
using System.Windows;
using System.Windows.Input;

namespace PL
{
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

        public Login()
        {
            InitializeComponent();
            LoadConfig();

            MouseDown += (s, e) => { if (e.LeftButton == MouseButtonState.Pressed) DragMove(); };
        }

        private void LoadConfig()
        {
            try
            {
                Configuration = s_bl.Admin.GetConfig();
            }
            catch
            {
            }
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!int.TryParse(txtManagerId.Text, out int enteredId))
                {
                    MessageBox.Show("Please enter a valid numeric ID.");
                    return;
                }

                string enteredPassword = txtPassword.Password;
                var config = s_bl.Admin.GetConfig();

                if (config != null && enteredId == config.ManagerId && enteredPassword == config.ManagerPassword)
                {
                    new MainWindow1().Show();
                    this.Close();


                    return;
                }

                BO.Courier? courier = null;
                try
                {
                    courier = s_bl.Couriers.Read(enteredId, enteredId);
                }
                catch (Exception)
                {
                }

                if (courier != null)
                {
                    new CourierMainWindow(courier.Id, courier.Id).Show();
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Invalid ID or Password. Please try again.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"System Error: {ex.Message}");
            }
        }

        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
    }
}