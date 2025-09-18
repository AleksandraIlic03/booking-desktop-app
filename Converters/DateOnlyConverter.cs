using System;
using System.Globalization;
using System.Windows.Data;

namespace BookingApp.Converters
{
    public class DateOnlyConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is DateTime dt)
                return dt.ToString("dd/MM/yyyy");
            return string.Empty;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (DateTime.TryParseExact(value as string, "dd/MM/yyyy", culture, DateTimeStyles.None, out var dt))
                return dt;
            return DateTime.MinValue;
        }
    }
}