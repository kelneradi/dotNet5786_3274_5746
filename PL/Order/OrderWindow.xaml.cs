using System;
using System.Windows;
using BlApi;
using System.Windows.Input;
using System.Threading.Tasks;

namespace PL.Order
{
    public partial class OrderWindow : Window
    {
        private static readonly IBl s_bl = Factory.Get();
        private readonly int _adminId;
        private readonly bool _isUpdate;
        private readonly Helpers.ObserverMutex _orderMutex = new();

        #region Dependency Properties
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
        #endregion

        public OrderWindow(int adminId, int orderId = 0)
        {
            
            if (adminId <= 0)
            {
                MessageBox.Show("Security Error: Invalid Manager session. Please log in again.", "Error", MessageBoxButton.OK, MessageBoxImage.Hand);
                Close();
                return;
            }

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

                
                s_bl.Orders.AddObserver(orderId, () => Dispatcher.Invoke(() => LoadOrderData(orderId)));
            }
        }

        private void LoadOrderData(int id)
        {
            
            if (_orderMutex.CheckAndSetLoadInProgressOrRestartRequired())
                return;

            Dispatcher.BeginInvoke(async () =>
            {
                try
                {
                    var freshOrder = s_bl.Orders.Read(_adminId, id);
                    if (freshOrder == null)
                    {
                        MessageBox.Show("Order no longer exists!", "Error");
                        Close();
                        return;
                    }
                    CurrentOrder = freshOrder;
                }
                catch (Exception)
                {
                    
                }
                finally
                {
                    
                    if (await _orderMutex.UnsetLoadInProgressAndCheckRestartRequested())
                        LoadOrderData(id);
                }
            });
        }


        private async void BtnAddUpdate_Click(object sender, RoutedEventArgs e)
        {
            if (CurrentOrder == null) return;

            
            Mouse.OverrideCursor = Cursors.Wait;

            try
            {
                if (_isUpdate)
                {
                    
                    await s_bl.Orders.UpdateOrderAsync(_adminId, CurrentOrder);
                    MessageBox.Show("Order updated successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                   
                    await s_bl.Orders.AddOrderAsync(_adminId, CurrentOrder);
                    MessageBox.Show("Order added successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                Close();
            }
            catch (Exception ex)
            {
                
                MessageBox.Show(ex.Message, "Operation Failed", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                
                Mouse.OverrideCursor = null;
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

           
            if (_isUpdate && CurrentOrder != null)
                s_bl.Orders.RemoveObserver(CurrentOrder.Id, () => { });
        }
    }
}