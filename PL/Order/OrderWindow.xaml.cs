using System;
using System.Windows;
using BlApi;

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

        public string ButtonText
        {
            get => (string)GetValue(ButtonTextProperty);
            set => SetValue(ButtonTextProperty, value);
        }
        public static readonly DependencyProperty ButtonTextProperty =
            DependencyProperty.Register(nameof(ButtonText), typeof(string), typeof(OrderWindow), new PropertyMetadata("Add"));

        private Action? _orderObserver;

        public OrderWindow(int adminId, int orderId = 0)
        {
            _adminId = adminId;
            InitializeComponent();

            if (orderId == 0) 
            {
                _isUpdate = false;
                ButtonText = "Add";
                CurrentOrder = new BO.Order { CreatedAt = DateTime.Now };
            }
            else 
            {
                _isUpdate = true;
                ButtonText = "Update";
                LoadOrderData(orderId);

                _orderObserver = () => Dispatcher.Invoke(() => LoadOrderData(orderId));
                s_bl.Orders.AddObserver(orderId, _orderObserver);

            }
        }

        private void LoadOrderData(int id)
        {
            try
            {
                CurrentOrder = s_bl.Orders.Read(_adminId, id);
                if (CurrentOrder == null)
                {
                    MessageBox.Show("Order no longer exists!", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                    Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load: {ex.Message}", "Fetch Error", MessageBoxButton.OK, MessageBoxImage.Error);
                Close();
            }
        }

        private void BtnAddUpdate_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (CurrentOrder == null) return;

                if (_isUpdate)
                {
                    s_bl.Orders.UpdateOrder(_adminId, CurrentOrder);
                    MessageBox.Show("Order updated successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information); // [cite: 32]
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
                MessageBox.Show(ex.Message, "Operation Failed", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Window_MouseDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (e.LeftButton == System.Windows.Input.MouseButtonState.Pressed) DragMove();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e) => Close();

        protected override void OnClosed(EventArgs e)
        {
            base.OnClosed(e);

            if (_isUpdate && CurrentOrder != null && _orderObserver != null)
            {
                s_bl.Orders.RemoveObserver(CurrentOrder.Id, _orderObserver);
            }

        }
    }
}