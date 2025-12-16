using System;
using System.Windows;
using static PL.Enums;

namespace PL
{
   
    public partial class ListSelectionWindow : Window
    {
        public ListType SelectedListType { get; set; } = ListType.None;

        public ListSelectionWindow() => InitializeComponent(); 

        private void btnDeliveries_Click(object sender, RoutedEventArgs e)
        {
            SelectedListType = ListType.Deliveries;
            this.Close();
        }

        private void btnOrders_Click(object sender, RoutedEventArgs e)
        {
            SelectedListType = ListType.Orders;
            this.Close();
        }

        private void btnVolunteers_Click(object sender, RoutedEventArgs e)
        {
            SelectedListType = ListType.Couriers;
            this.Close();
        }
    }
}