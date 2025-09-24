using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Windows.Data;
using System.Windows.Media.Imaging;

namespace BookingApp.Converters
{
    public class RelativeToAbsolutePathConverter : IValueConverter
    {
        private const string PlaceholderPath = "Resources/Images/city_placeholder.png";

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var result = new List<BitmapImage>();

            if (value is IList list && list.Count > 0)
            {
                string projectDir = Path.GetFullPath(
                    Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\..")
                );

                foreach (var item in list)
                {
                    string relativePath = item?.ToString();
                    //if (string.IsNullOrEmpty(relativePath))
                        //relativePath = PlaceholderPath;

                    string fullPath = Path.Combine(projectDir, relativePath.Replace("/", "\\"));
                    if (File.Exists(fullPath))
                    {
                        result.Add(new BitmapImage(new Uri(fullPath)));
                    }
                }
            }

            return result;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
