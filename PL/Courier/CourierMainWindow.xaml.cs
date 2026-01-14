using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using BO;
using PL.Order;

namespace PL.Courier;

public partial class CourierMainWindow : Window
{
    private static readonly BlApi.IBl s_bl = BlApi.Factory.Get();

    private int courierId;
    private int requesterId;

    public CourierMainWindow(int corierId)
    {
        InitializeComponent();
        DataContext = this;
        this.courierId = corierId;
        this.requesterId = corierId;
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

    public int EnteredId { get; }

    public static readonly DependencyProperty IsOrderActiveProperty =
        DependencyProperty.Register("IsOrderActive", typeof(bool), typeof(CourierMainWindow), new PropertyMetadata(false));

    #endregion Dependency Properties

    #region Button Event Handlers

    private void BtnUpdateProfile_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            s_bl.Couriers.UpdateCourier(requesterId, CurrentCourier);
            MessageBox.Show("Profile changes have been saved successfully.", "Update Confirmed", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Failed to update profile: {ex.Message}", "Database Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void BtnPickOrder_Click(object sender, RoutedEventArgs e)
    {
        if (IsOrderActive)
        {
            MessageBox.Show("Action Denied: You cannot accept a new order while a delivery is in progress.", "Operational Constraint", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
        else
        {
            OpenOrdersWindow openOrdersWindow = new OpenOrdersWindow(requesterId, courierId);
            openOrdersWindow.ShowDialog();
            RefreshScreen();
        }
    }

    private void BtnFinishOrder_Click(object sender, RoutedEventArgs e)
    {
        if (CurrentOrder == null) return;

        var result = MessageBox.Show("Are you sure you want to mark this task as completed?", "Confirm Completion", MessageBoxButton.YesNo, MessageBoxImage.Question);
        if (result == MessageBoxResult.No) return;

        try
        {

            s_bl.Couriers.RemoveObserver(courierId, ObservCourier);

            s_bl.Orders.CompleteDelivery(
            requesterId,
            courierId,
            CurrentOrder.DeliveryId
            );


            IsOrderActive = false;
            CurrentOrder = null;

            MessageBox.Show("Delivery successfully finalized and logged.", "Process Complete", MessageBoxButton.OK, MessageBoxImage.Information);

            RefreshScreen();
            s_bl.Couriers.AddObserver(courierId, ObservCourier);
        }
        catch (Exception ex)
        {
            s_bl.Couriers.AddObserver(courierId, ObservCourier);
            MessageBox.Show($"Completion failed: {ex.Message}", "System Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void BtnHistory_Click(object sender, RoutedEventArgs e)
    {
        new CourierHistoryWindow(requesterId, courierId).Show();
    }


    private void Logout_Click(object sender, RoutedEventArgs e)
    {

        new PL.Login().Show();


        this.Close();
    }

    #endregion Button Event Handlers

    #region Observer Pattern

    private void ObservCourier()
    {
        Dispatcher.Invoke(() => RefreshScreen());
    }

    private void Window_Loaded(object sender, RoutedEventArgs e)
    {
        s_bl.Couriers.AddObserver(courierId, ObservCourier);
    }

    private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
    {
        s_bl.Couriers.RemoveObserver(courierId, ObservCourier);
    }
    #endregion Observer Pattern

    private void RefreshScreen()
    {
        try
        {
            
            BO.Courier? BLCourier = s_bl.Couriers.Read(requesterId, courierId);

            if (BLCourier != null)
            {
                
                CurrentCourier = BLCourier;
                CurrentOrder = BLCourier.CurrentOrder;

               
                IsOrderActive = (CurrentOrder != null);

                System.Diagnostics.Debug.WriteLine($"Refresh: OrderActive={IsOrderActive}, OrderId={CurrentOrder?.OrderId}");
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Data Sync Error: {ex.Message}");
        }
    }
}