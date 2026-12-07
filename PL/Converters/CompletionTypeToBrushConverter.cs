using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace PL.Converters
{
    /// <summary>
    /// Converts CompletionType (Delivered/Cancelled) to background colors for history records
    /// </summary>
    public class CompletionTypeToBrushConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            
            string status = value?.ToString();

            return status switch
            {
               
                "Delivered" => new SolidColorBrush(Color.FromArgb(80, 0, 255, 0)),

                
                "Cancelled" => new SolidColorBrush(Color.FromArgb(80, 255, 0, 0)),
                _ => Brushes.Transparent
            };
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}