using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Media;
namespace BookingApp.Service.OwnerService.OwnerHelper
{
    public  class TextBoxValidator
    {
        private static readonly Regex _lettersRegex = new(@"^[a-zA-Z\s]*$");

        public static bool Validate(TextBox box, TextBlock errorText)
        {
            if (string.IsNullOrWhiteSpace(box.Text) || !_lettersRegex.IsMatch(box.Text))
            {
                errorText.Text = "Polje može sadržati samo slova!";
                errorText.Visibility = System.Windows.Visibility.Visible;
                box.BorderBrush = Brushes.Red;
                return false;
            }

            errorText.Visibility = System.Windows.Visibility.Collapsed;
            box.ClearValue(Border.BorderBrushProperty);
            return true;
        }
    }
}
