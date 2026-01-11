using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using BO;

namespace PL.Courier;

/// <summary>
/// Interaction logic for CourierHistoryWindow.xaml
/// </summary>
public partial class CourierHistoryWindow : Window
{
    static readonly BlApi.IBl s_bl = BlApi.Factory.Get();
    private int _currentAskerId;
    private int _viewedCourierId;

    public CourierHistoryWindow(int askerId, int courierId)
    {
        InitializeComponent();
        this.DataContext = this; 

        _currentAskerId = askerId;
        _viewedCourierId = courierId;

        LoadData();
    }

    #region Dependency Properties

    public IEnumerable<BO.ClosedDeliveryInList> ClosedDeliveryList
    {
        get { return (IEnumerable<BO.ClosedDeliveryInList>)GetValue(ClosedDeliveryListProperty); }
        set { SetValue(ClosedDeliveryListProperty, value); }
    }

    public static readonly DependencyProperty ClosedDeliveryListProperty =
        DependencyProperty.Register("ClosedDeliveryList", typeof(IEnumerable<BO.ClosedDeliveryInList>), typeof(CourierHistoryWindow));

    public OrderType? SelectedOrderType
    {
        get { return (OrderType?)GetValue(SelectedOrderTypeProperty); }
        set { SetValue(SelectedOrderTypeProperty, value); }
    }
    public static readonly DependencyProperty SelectedOrderTypeProperty =
        DependencyProperty.Register("SelectedOrderType", typeof(OrderType?), typeof(CourierHistoryWindow),
            new PropertyMetadata(null, (d, e) => ((CourierHistoryWindow)d).LoadData()));

    
    public ClosedDeliverySortBy? SelectedSortBy
    {
        get { return (ClosedDeliverySortBy?)GetValue(SelectedSortByProperty); }
        set { SetValue(SelectedSortByProperty, value); }
    }
    public static readonly DependencyProperty SelectedSortByProperty =
        DependencyProperty.Register("SelectedSortBy", typeof(ClosedDeliverySortBy?), typeof(CourierHistoryWindow),
            new PropertyMetadata(null, (d, e) => ((CourierHistoryWindow)d).LoadData()));

    public IEnumerable<OrderType> OrderTypes => Enum.GetValues(typeof(OrderType)).Cast<OrderType>();
    public IEnumerable<ClosedDeliverySortBy> SortOptions => Enum.GetValues(typeof(ClosedDeliverySortBy)).Cast<ClosedDeliverySortBy>();

    #endregion Dependency Properties

    private void LoadData()
    {
        try
        {
            ClosedDeliveryList = s_bl.Orders.GetClosedDeliveriesForCourier(
                _currentAskerId,
                _viewedCourierId,
                SelectedOrderType,
                SelectedSortBy);
        }
        catch (BO.BLUnauthorizedException)
        {
            MessageBox.Show("no permission to view this courier's details.", "Access Denied", MessageBoxButton.OK, MessageBoxImage.Warning);
            this.Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void Close_Click(object sender, RoutedEventArgs e)
    {
        this.Close();
    }

    private void BtnReset_Click(object sender, RoutedEventArgs e)
    {
        SelectedOrderType = null;
        SelectedSortBy = null;
        
    }
}