using System.Windows;
using BO;
using PL.Order;

namespace PL.Courier;

    /// <summary>
    /// Interaction logic for CourierMainWindow.xaml
    /// </summary>
    public partial class CourierMainWindow : Window
    {
    private static readonly BlApi.IBl s_bl = BlApi.Factory.Get();

    private int courierId;
    private int askerId;

    public CourierMainWindow(int corierId, int askerId)
        {
            InitializeComponent();
        DataContext = this;
        this.courierId = corierId;
        this.askerId = askerId;

        RefreshScreen();
    }

    #region Dependency Properties
    public BO.Courier CurrentCourier
    {
        get { return (BO.Courier)GetValue(CurrentCourierProperty); }
        set { SetValue(CurrentCourierProperty, value); }
    }

    public static readonly DependencyProperty CurrentCourierProperty =
        DependencyProperty.Register("CurrentCourier", typeof(BO.Courier), typeof(CourierMainWindow), new PropertyMetadata(null));

    public BO.OrderInProgress? CurrentOrder
    {
        get { return (BO.OrderInProgress?)GetValue(CurrentOrderProperty); }
        set { SetValue(CurrentOrderProperty, value); }
    }

    public static readonly DependencyProperty CurrentOrderProperty =
        DependencyProperty.Register("CurrentOrder", typeof(BO.OrderInProgress), typeof(CourierMainWindow), new PropertyMetadata(null));

    public bool IsOrderActive
    {
        get { return (bool)GetValue(IsOrderActiveProperty); }
        set { SetValue(IsOrderActiveProperty, value); }
    }

    public static readonly DependencyProperty IsOrderActiveProperty =
        DependencyProperty.Register("IsOrderActive", typeof(bool), typeof(CourierMainWindow), new PropertyMetadata(false));

    #endregion Dependency Properties

    #region Button Event Handlers

    private void BtnUpdateProfile_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            s_bl.Courier.UpdateDataOfCourier(askerId, CurrentCourier);
            MessageBox.Show("Your profile details have been successfully updated in the system.", "Update Successful", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Failed to update profile: {ex.Message}", "Update Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void BtnPickOrder_Click(object sender, RoutedEventArgs e)
    {
        if (IsOrderActive)
        {
            MessageBox.Show("You cannot select a new order while another delivery is currently in progress. Please complete your current task first.", "Action Restricted", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
        else
        {
            OpenOrdersWindow openOrdersWindow = new OpenOrdersWindow(askerId, courierId);
            openOrdersWindow.ShowDialog();
            RefreshScreen();
        }
    }

    private void BtnFinishOrder_Click(object sender, RoutedEventArgs e)
    {
        if (CurrentOrder == null) return;

        // Optional: Adding a confirmation before finishing
        var result = MessageBox.Show("Are you sure you want to mark this delivery as completed?", "Confirm Completion", MessageBoxButton.YesNo, MessageBoxImage.Question);
        if (result == MessageBoxResult.No) return;

        try
        {
            s_bl.Courier.RemoveObserver(courierId, ObservCourier);

            s_bl.Order.EndTreatmentOfOrder(askerId, courierId, CurrentOrder.OrderId);

            IsOrderActive = false;
            CurrentOrder = null;

            MessageBox.Show("Order has been successfully delivered and logged in the system.", "Delivery Completed", MessageBoxButton.OK, MessageBoxImage.Information);

            RefreshScreen();
            s_bl.Courier.AddObserver(courierId, ObservCourier);
        }
        catch (Exception ex)
        {
            s_bl.Courier.AddObserver(courierId, ObservCourier);
            MessageBox.Show($"An error occurred while finalizing the order: {ex.Message}", "Execution Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void BtnHistory_Click(object sender, RoutedEventArgs e)
    {
        new CourierHistoryWindow(askerId, courierId).Show();
    }
    #endregion Button Event Handlers

    #region Observer Pattern
    private void ObservCourier()
    {
        Dispatcher.Invoke(() => RefreshScreen());
    }

    private void Window_Loaded(object sender, RoutedEventArgs e)
    {
        s_bl.Courier.AddObserver(courierId, ObservCourier);
    }

    private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
    {
        s_bl.Courier.RemoveObserver(courierId, ObservCourier);
    }
    #endregion Observer Pattern

    private void RefreshScreen()
    {
        try
        {
            BO.Courier? BLCourier = s_bl.Courier.Read(askerId, courierId);

            if (BLCourier != null)
            {
                CurrentCourier = BLCourier;
                CurrentOrder = BLCourier.CurrentOrder;
                IsOrderActive = (CurrentOrder != null);
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Refresh Error: {ex.Message}");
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
