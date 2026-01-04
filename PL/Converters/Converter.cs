
/*
using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;
using BO;

namespace PL.Converters
{
    /// <summary>
    /// Converts OrderStatus enum to a background color
    /// </summary>
    public class OrderStatusToBrushConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is OrderStatus status)
            {
                return status switch
                {
                    OrderStatus.Open => Brushes.LightBlue,
                    OrderStatus.InProgress => Brushes.Khaki,
                    OrderStatus.Delivered => Brushes.LightGreen,
                    OrderStatus.OrdererRefused => Brushes.Orange,
                    OrderStatus.Cancelled => Brushes.IndianRed,
                    _ => Brushes.Transparent
                };
            }
            return Brushes.Transparent;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }

    /// <summary>
    /// Converts ScheduleStatus enum to a background color
    /// </summary>
    public class ScheduleStatusToBrushConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is ScheduleStatus status)
            {
                return status switch
                {
                    ScheduleStatus.OnTime => Brushes.LightGreen,
                    ScheduleStatus.InRisk => Brushes.Gold,
                    ScheduleStatus.Late => Brushes.IndianRed,
                    _ => Brushes.Transparent
                };
            }
            return Brushes.Transparent;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }
}
*/