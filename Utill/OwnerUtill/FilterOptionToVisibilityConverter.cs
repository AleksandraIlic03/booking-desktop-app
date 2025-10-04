using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace BookingApp.Utill  // <<< PROVERI OVDE
{
    public class FilterOptionToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            string selectedOption = value as string;
            string target = parameter as string;

            if (selectedOption == "Jedna" && target == "YearFrom")
                return Visibility.Visible;

            if (selectedOption == "Opseg" && (target == "YearFrom" || target == "YearTo"))
                return Visibility.Visible;

            return Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
