using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Windows.Data;

namespace BookingApp.Converters
{
    public class RelativeToAbsolutePathFirstConverter : IValueConverter
    {
        private const string PlaceholderPath = "Resources/Images/city_placeholder.png";

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            string relativePath = null;

            if (value is string s && !string.IsNullOrWhiteSpace(s))
            {
                relativePath = s;
            }
            else if (value is IList list && list.Count > 0)
            {
                relativePath = list[0]?.ToString();
            }

            if (string.IsNullOrEmpty(relativePath))
                relativePath = PlaceholderPath;

            string projectDir = Path.GetFullPath(
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\..")
            );

            return Path.Combine(projectDir, relativePath.Replace("/", "\\"));
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
