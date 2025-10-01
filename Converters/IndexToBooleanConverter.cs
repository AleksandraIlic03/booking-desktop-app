using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace BookingApp.Converters
{
    public class IndexToBooleanConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            int index = (int)value;

            if (parameter != null && parameter.ToString() == "Visibility")
            {
                return index == 0 ? Visibility.Visible : Visibility.Collapsed;
            }

            return index == 0;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
