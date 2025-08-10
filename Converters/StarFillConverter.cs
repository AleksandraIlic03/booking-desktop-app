using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace BookingApp.Converters
{
    public class StarFillConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is int rating && parameter is string starIndexStr && int.TryParse(starIndexStr, out int starIndex))
            {
                return rating >= starIndex ? Brushes.Gold : Brushes.Gray;
            }
            return Brushes.Gray;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
