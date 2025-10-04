using System;
using System.Globalization;
using System.Windows.Data;

namespace BookingApp.Converters
{
    public class CultureInfoToShortLanguageConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is CultureInfo ci)
            {
                return ci.EnglishName.Split('(')[0].Trim();
            }
            return value?.ToString();
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
