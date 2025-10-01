using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace BookingApp.Utill
{
    public class FilterOptionMultiConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            string filterOption = values[0] as string;
            string from = values[1]?.ToString() ?? "";
            string to = values[2]?.ToString() ?? "";
            string target = parameter as string;

            if (target == "Label")
            {
                if (filterOption == "Jedna")
                    return $"Mesec: {from}";
                else if (filterOption == "Opseg")
                    return $"Meseci: od {from} do {to}";
                else
                    return "";
            }
            else if (target == "From")
            {
                if (filterOption == "Jedna" || filterOption == "Opseg")
                    return Visibility.Visible;
                return Visibility.Collapsed;
            }
            else if (target == "To")
            {
                if (filterOption == "Opseg")
                    return Visibility.Visible;
                return Visibility.Collapsed;
            }

            return DependencyProperty.UnsetValue;
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
