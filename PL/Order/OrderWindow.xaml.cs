using BlApi;
using System;
using System.Windows;

namespace PL.Order
{
    public partial class OrderWindow : Window
    {
        private static readonly IBl s_bl = Factory.Get();
        private readonly int _adminId;
        private readonly bool _isUpdate;

        
        public BO.Order? CurrentOrder
        {
            get => (BO.Order?)GetValue(CurrentOrderProperty);
            set => SetValue(CurrentOrderProperty, value);
        }

        public static readonly DependencyProperty CurrentOrderProperty =
            DependencyProperty.Register(nameof(CurrentOrder), typeof(BO.Order), typeof(OrderWindow), new PropertyMetadata(null));
        private int managerId;
        private BO.Order fullOrder;

        public Array OrderTypes => Enum.GetValues(typeof(BO.OrderType));
        public Array OrderStatuses => Enum.GetValues(typeof(BO.OrderStatus));
        public Array ScheduleStatuses => Enum.GetValues(typeof(BO.ScheduleStatus));

        public OrderWindow(int adminId, int orderId = 0)
        {
            _adminId = adminId;

           
            InitializeComponent();

            if (orderId == 0)
            {
                _isUpdate = false;
                CurrentOrder = new BO.Order { CreatedAt = DateTime.Now };
            }
            else
            {
                _isUpdate = true;
                try
                {
                    
                    CurrentOrder = s_bl.Orders.Read(adminId, orderId);

                    
                    if (CurrentOrder == null)
                    {
                        MessageBox.Show("Order not found!");
                        Close();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to load: {ex.Message}");
                    Close();
                }
            }

            
            this.DataContext = this;
        }
        public OrderWindow(int managerId, BO.Order fullOrder)
        {
            this.managerId = managerId;
            this.fullOrder = fullOrder;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (CurrentOrder == null) return;

                if (_isUpdate)
                {
                    s_bl.Orders.UpdateOrder(_adminId, CurrentOrder);
                    MessageBox.Show("Order updated successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    s_bl.Orders.AddOrder(_adminId, CurrentOrder);
                    MessageBox.Show("Order added successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e) => Close();
    }
}