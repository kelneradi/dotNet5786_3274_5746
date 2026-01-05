using System;
using System.Windows;
using BlApi;

namespace PL.Order
{
    /// <summary>
    /// Interaction logic for OrderWindow.xaml
    /// </summary>
    public partial class OrderWindow : Window
    {
        private static readonly IBl s_bl = Factory.Get();

        private readonly int _adminId;
        private readonly bool _isUpdate;

        /// <summary>
        /// Order being added or updated.
        /// </summary>
        public BO.Order Order { get; set; }
        public Array OrderTypes => Enum.GetValues(typeof(BO.OrderType));

        /// <summary>
        /// Constructor for adding a new order.
        /// </summary>
        public OrderWindow(int adminId)
        {
            _adminId = adminId;
            _isUpdate = false;

            Order = new BO.Order();

            InitializeComponent();
        }

        /// <summary>
        /// Constructor for updating an existing order.
        /// </summary>
        public OrderWindow(int adminId, BO.Order order)
        {
            _adminId = adminId;
            _isUpdate = true;

            Order = order;

            InitializeComponent();
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (_isUpdate)
                {
                    s_bl.Orders.UpdateOrder(_adminId, Order);
                }
                else
                {
                    s_bl.Orders.AddOrder(_adminId, Order);
                }

                Close(); 
            }
            catch (BO.BLUnauthorizedException)
            {
                MessageBox.Show(
                    "You do not have permission to perform this action.",
                    "Access denied",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
