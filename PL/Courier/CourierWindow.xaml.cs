using System;
using System.Windows;
using BO;
using BlApi;
using Helpers;

namespace PL.Courier
{
    public partial class CourierWindow : Window
    {
        static readonly IBl s_bl = Factory.Get();

        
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
        
        public CourierWindow(int id = 0)
        {
            InitializeComponent();
            


            ButtonText = id == 0 ? "Add" : "Update";

            try
            {
                if (id != 0)
                {
                    
                    CurrentCourier = s_bl.Couriers.Read(id, id);
                }
                else
                {
                    
                    CurrentCourier = new BO.Courier()
                    {
                        Id = 0,
                        Active = true,
                        StartWork = DateTime.Now,
                        Role = UserRole.Courier,
                        ShippingType = ShippingType.Foot
                    };
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading data: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                this.Close();
            }
        }
        public BO.Config Configuration
        {
            get { return (BO.Config)GetValue(ConfigurationProperty); }
            set { SetValue(ConfigurationProperty, value); }
        }
        public static readonly DependencyProperty ConfigurationProperty =
            DependencyProperty.Register("Configuration", typeof(BO.Config), typeof(CourierWindow), new PropertyMetadata(new BO.Config()));


        private void btnAddUpdate_Click(object sender, RoutedEventArgs e)
        {
           
            try
            {
                if (ButtonText == "Add")
                {
                    s_bl.Couriers.AddCourier(Configuration.ManagerId,CurrentCourier!);
                    MessageBox.Show("Courier added successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    s_bl.Couriers.UpdateCourier(Configuration.ManagerId, CurrentCourier!);
                    MessageBox.Show("Courier updated successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                this.Close(); 
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}