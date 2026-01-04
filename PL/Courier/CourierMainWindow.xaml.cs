using System.Windows;

namespace PL.Courier
{
    public partial class CourierMainWindow : Window
    {
        public CourierMainWindow()
        {
            InitializeComponent();
        }

        private void UpdateProfile_Click(object sender, RoutedEventArgs e)
        {
            // TODO: update courier profile
            MessageBox.Show("Profile update not implemented yet");
        }

        private void FinishDelivery_Click(object sender, RoutedEventArgs e)
        {
            // TODO: finish current delivery
            MessageBox.Show("Finish delivery not implemented yet");
        }

        private void ChooseOrder_Click(object sender, RoutedEventArgs e)
        {
            // TODO: open choose order window
            MessageBox.Show("Choose order not implemented yet");
        }

        private void History_Click(object sender, RoutedEventArgs e)
        {
            // TODO: open delivery history
            MessageBox.Show("History not implemented yet");
        }

        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
