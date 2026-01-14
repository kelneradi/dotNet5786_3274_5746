using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;
using BO;

namespace PL.Converters
{
    /// <summary>
    /// Converts OrderStatus enum values to background colors matching the Coffee theme
    /// </summary>
    public class OrderStatusToBrushConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is OrderStatus status)
            {
                return status switch
                {
                   
                    OrderStatus.Open => (Brush)new BrushConverter().ConvertFrom("#A2D2FF"), 
                    
                    OrderStatus.InProgress => (Brush)new BrushConverter().ConvertFrom("#FFB74D"), 
                    
                    OrderStatus.Delivered => (Brush)new BrushConverter().ConvertFrom("#81C784"), 
                    
                    OrderStatus.OrdererRefused => (Brush)new BrushConverter().ConvertFrom("#FF8A65"), 
                    
                    OrderStatus.Cancelled => (Brush)new BrushConverter().ConvertFrom("#E57373"), 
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