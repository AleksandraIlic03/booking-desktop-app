using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace BookingApp.Converters
{
    public class StarImageConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            int fullStars = System.Convert.ToInt32(value);
            int emptyStars = 5 - fullStars;

            var images = new List<string>();

            for (int i = 0; i < fullStars; i++)
                images.Add("/Resources/Images/star.png");

            for (int i = 0; i < emptyStars; i++)
                images.Add("/Resources/Images/gray_star.png");

            return images;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }
}
