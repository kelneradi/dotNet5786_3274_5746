using System;
using System.Windows;
using BO;
using BlApi;

namespace PL.Courier
{
    public partial class CourierWindow : Window
    {
        
        static readonly IBl s_bl = Factory.Get();

        
        public BO.Courier? CurrentCourier
        {
            get { return (BO.Courier?)GetValue(CurrentCourierProperty); }
            set { SetValue(CurrentCourierProperty, value); }
        }

        public static readonly DependencyProperty CurrentCourierProperty =
            DependencyProperty.Register("CurrentCourier", typeof(BO.Courier), typeof(CourierWindow), new PropertyMetadata(null));

        
        public CourierWindow(int id = 0)
        {
            ButtonText = id == 0 ? "Add" : "Update";
            InitializeComponent();

            try
            {
                CurrentCourier = (id != 0)
                    ? s_bl.Couriers.Read(id,id)
                    : new BO.Courier()
                    {
                        Id = 0,
                        FullName = "",
                        Phone = "",
                        Mail = "",
                        Active = true,
                        Password = "",
                        ShippingType = ShippingType.Foot,
                        StartWork = DateTime.Now,
                        Role = UserRole.Courier
                    };
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading data: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                this.Close();
            }
        }
    }
}