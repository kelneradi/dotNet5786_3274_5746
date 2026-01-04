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
            DependencyProperty.Register(
                "Configuration",
                typeof(BO.Config),
                typeof(Login),
                new PropertyMetadata(null)
            );

        public void ConfigObserver()
        {
            Dispatcher.Invoke(() =>
            {
                Configuration = s_bl.Admin.GetConfig();
            });
        }

        public Login()
        {
            InitializeComponent();

            try
            {
                Configuration = s_bl.Admin.GetConfig();
                s_bl.Admin.AddConfigObserver(ConfigObserver);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Initialization error: {ex.Message}");
            }

            MouseDown += (s, e) =>
            {
                if (e.LeftButton == MouseButtonState.Pressed)
                    DragMove();
            };
        }

        protected override void OnClosed(EventArgs e)
        {
            s_bl.Admin.RemoveConfigObserver(ConfigObserver);
            base.OnClosed(e);
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!int.TryParse(txtManagerId.Text, out int enteredId)) return;
                string enteredPassword = txtPassword.Password;

                var config = s_bl.Admin.GetConfig();

                if (config != null && enteredId == config.ManagerId && enteredPassword == config.ManagerPassword)
                {
                    var main = new MainWindow();
                    Application.Current.MainWindow = main;
                    main.Show();
                    this.Close();


                    return;
                }

                BO.Courier? courier = null;
                try
                {
                    courier = s_bl.Couriers.Read(enteredId, enteredId);
                }
                catch { }

                if (courier != null)
                {
                    var courierWindow = new CourierWindow(courier.Id);
                    Application.Current.MainWindow = courierWindow;
                    courierWindow.Show();
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Invalid ID or Password.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
    }
}