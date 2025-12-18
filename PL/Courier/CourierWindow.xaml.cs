using System.Windows;
using CourierBO = BO.Courier;

namespace PL.Courier
{
    public partial class CourierWindow : Window
    {
        //  Dependency Property: CurrentCourier 
        public CourierBO CurrentCourier
        {
            get => (CourierBO)GetValue(CurrentCourierProperty);
            set => SetValue(CurrentCourierProperty, value);
        }

        public static readonly DependencyProperty CurrentCourierProperty =
            DependencyProperty.Register(
                nameof(CurrentCourier),
                typeof(CourierBO),
                typeof(CourierWindow)
            );

        // Dependency Property: ButtonText 
        public string ButtonText
        {
            get => (string)GetValue(ButtonTextProperty);
            set => SetValue(ButtonTextProperty, value);
        }

        public static readonly DependencyProperty ButtonTextProperty =
            DependencyProperty.Register(
                nameof(ButtonText),
                typeof(string),
                typeof(CourierWindow)
            );

        public CourierWindow(int id = 0)
        {
            ButtonText = id == 0 ? "Add" : "Update";
            InitializeComponent();

            CurrentCourier = new CourierBO();
        }

        private void btnAddUpdate_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
