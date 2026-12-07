using BlApi;
using BO;
using System;
using System.Windows;
using System.Windows.Input;

namespace PL.Courier;

/// <summary>
/// Courier Dashboard - Handles profile and active deliveries.
/// </summary>
public partial class CourierMainWindow : Window
{
    private static readonly IBl s_bl = Factory.Get();
    private readonly int _courierId;
    private readonly Helpers.ObserverMutex _courierMutex = new();


    #region Dependency Properties
    public BO.Courier CurrentCourier
    {
        get => (BO.Courier)GetValue(CurrentCourierProperty);
        set => SetValue(CurrentCourierProperty, value);
    }
    public static readonly DependencyProperty CurrentCourierProperty =
        DependencyProperty.Register(nameof(CurrentCourier), typeof(BO.Courier), typeof(CourierMainWindow));

    public BO.OrderInProgress? CurrentOrder
    {
        get => (BO.OrderInProgress?)GetValue(CurrentOrderProperty);
        set => SetValue(CurrentOrderProperty, value);
    }
    public static readonly DependencyProperty CurrentOrderProperty =
        DependencyProperty.Register(nameof(CurrentOrder), typeof(BO.OrderInProgress), typeof(CourierMainWindow));

    public bool IsOrderActive
    {
        get => (bool)GetValue(IsOrderActiveProperty);
        set => SetValue(IsOrderActiveProperty, value);
    }
    public static readonly DependencyProperty IsOrderActiveProperty =
        DependencyProperty.Register(nameof(IsOrderActive), typeof(bool), typeof(CourierMainWindow), new PropertyMetadata(false));
    public double Earnings
    {
        get => (double)GetValue(EarningsProperty);
        set => SetValue(EarningsProperty, value);
    }
    public static readonly DependencyProperty EarningsProperty =
        DependencyProperty.Register(nameof(Earnings), typeof(double), typeof(CourierMainWindow), new PropertyMetadata(0.0));
    #endregion

    public CourierMainWindow(int courierId)
    {
        InitializeComponent();
        _courierId = courierId;
        RefreshScreen();
        //this is a registeration for the event of dragging the window
        MouseDown += (s, e) =>
        {
            if (e.LeftButton == MouseButtonState.Pressed) DragMove(); // Enable window dragging
        };
    }

    private void Window_Loaded(object sender, RoutedEventArgs e)
    {
        s_bl.Couriers.AddObserver(_courierId, ObservCourier);
    }

    private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
    {
        s_bl.Couriers.RemoveObserver(_courierId, ObservCourier);
    }

    private void ObservCourier()
    {
        
        if (_courierMutex.CheckAndSetLoadInProgressOrRestartRequired())
            return;

        Dispatcher.BeginInvoke(async () =>
        {
            try
            {
                RefreshScreen();
            }
            finally
            {
                
                if (await _courierMutex.UnsetLoadInProgressAndCheckRestartRequested())
                    ObservCourier();
            }
        });
    }

    private void RefreshScreen()
    {
        try
        {
            
            BO.Courier? blCourier = s_bl.Couriers.Read(_courierId, _courierId);
            double currentSalary = 0;
            if (blCourier != null)
            {
                currentSalary = s_bl.Couriers.CalculateSalary(_courierId);
            }


            if (blCourier != null)
            {
                CurrentCourier = blCourier;

                CurrentOrder = blCourier.CurrentOrder;
                IsOrderActive = (CurrentOrder != null);
                Earnings = currentSalary;
            }
        }
        catch (Exception ex)
        {
            
            System.Diagnostics.Debug.WriteLine(ex.Message);
        }
    }

    #region Interaction Handlers
    private void Exit_Click(object sender, RoutedEventArgs e) => Application.Current.Shutdown();

    private void Window_MouseDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
    {
        if (e.LeftButton == System.Windows.Input.MouseButtonState.Pressed) DragMove();
    }

    private void BtnUpdateProfile_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            s_bl.Couriers.UpdateCourierAsync(_courierId, CurrentCourier);
            MessageBox.Show("Profile updated!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Update Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private async void BtnFinishOrder_Click(object sender, RoutedEventArgs e)
    {
        if (CurrentOrder == null) return;
        try
        {
            Mouse.OverrideCursor = Cursors.Wait;
            await s_bl.Orders.CompleteDeliveryAsync(_courierId, _courierId, CurrentOrder.DeliveryId);
            MessageBox.Show("Delivery finished!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
            RefreshScreen();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        finally
        {
            Mouse.OverrideCursor = null;
        }
    }

    private void BtnPickOrder_Click(object sender, RoutedEventArgs e) => new Order.OpenOrdersWindow(_courierId, _courierId).ShowDialog();
    private void BtnHistory_Click(object sender, RoutedEventArgs e) => new CourierHistoryWindow(_courierId, _courierId).Show();
    private void Logout_Click(object sender, RoutedEventArgs e) { new Login().Show(); Close(); }
    #endregion
}