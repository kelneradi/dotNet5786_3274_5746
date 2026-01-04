using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace PL.Converters
{
    public class NullToVisibilityConverter : IValueConverter
    {
        // parameter="Invert" => null -> Collapsed, not null -> Visible
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            bool invert = (parameter as string)?.Equals("Invert", StringComparison.OrdinalIgnoreCase) == true;
            bool isNull = value is null;

            if (invert) isNull = !isNull;

            return isNull ? Visibility.Visible : Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
            throw new NotImplementedException();
    }
}
