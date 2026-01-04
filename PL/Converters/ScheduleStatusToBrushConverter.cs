using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;
using BO;

namespace PL.Converters
{
    /// <summary>
    /// Converts ScheduleStatus enum values to background colors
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
        {
            throw new NotImplementedException();
        }
    }
}
