using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using BO;

namespace PL.Order
{
    public partial class OpenOrdersWindow : Window
    {
        // שימוש בממשק ה-BL הראשי שמנתב לפונקציות שכתבת ב-OrderManager
        private static readonly BlApi.IBl s_bl = BlApi.Factory.Get();

        private readonly int _askerId;
        private readonly int _courierId;

        // Dependency Property לרשימת ההזמנות - Binding ל-DataGrid ב-XAML
        public IEnumerable<BO.OpenOrderInList> OpenOrders
        {
            get => (IEnumerable<BO.OpenOrderInList>)GetValue(OpenOrdersProperty);
            set => SetValue(OpenOrdersProperty, value);
        }

        public static readonly DependencyProperty OpenOrdersProperty =
            DependencyProperty.Register("OpenOrders", typeof(IEnumerable<BO.OpenOrderInList>), typeof(OpenOrdersWindow));

        public OpenOrdersWindow(int askerId, int courierId)
        {
            InitializeComponent();
            _askerId = askerId;
            _courierId = courierId;

            // הגדרת ה-DataContext כדי שה-Binding ב-XAML יעבוד
            this.DataContext = this;

            LoadOrders();
        }

        private void LoadOrders()
        {
            try
            {
               
                OpenOrders = s_bl.Orders.GetOpenOrdersForCourier(_askerId, _courierId, null, null);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading orders: {ex.Message}", "Data Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnPick_Click(object sender, RoutedEventArgs e)
        {
            
            if (sender is Button btn && btn.Tag is int orderId)
            {
                try
                {
                    
                    s_bl.Orders.SelectOrderForDelivery(_askerId, _courierId, orderId);

                    MessageBox.Show("Order picked successfully! Check your main dashboard.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                    this.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to pick order: {ex.Message}", "Operational Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e) => this.Close();
    }
}