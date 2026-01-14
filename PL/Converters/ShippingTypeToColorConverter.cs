using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;



namespace PL.Converters
{
    public class ShippingTypeToColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is BO.ShippingType type)
            {
                return type switch
                {
                    BO.ShippingType.Foot => Brushes.Brown,
                    BO.ShippingType.Bike => Brushes.DarkGoldenrod,
                    BO.ShippingType.Motorcycle => Brushes.SandyBrown,
                    BO.ShippingType.Car => Brushes.Olive,
                    _ => Brushes.White
                };
            }
            return Brushes.Transparent;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => throw new NotImplementedException();
    }
    public class ShippingTypeToIconConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is BO.ShippingType type)
            {
                return type switch
                {
                    BO.ShippingType.Foot => "🚶",
                    BO.ShippingType.Bike => "🚲",
                    BO.ShippingType.Motorcycle => "🏍️",
                    BO.ShippingType.Car => "🚗",
                    _ => "❓"
                };
            }
            return "";
        }
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => throw new NotImplementedException();
    }

}