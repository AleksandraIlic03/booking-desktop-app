using BookingApp.Service.TouristService;
using BookingApp.Model;
using System.Windows;
using System.Windows.Controls;

namespace BookingApp.View.TouristView.Tabs._4_Settings
{
    public partial class TouristSettingsPage : Page
    {
        private UserDTO _currentUser;
        private App App => (App)Application.Current;

        public TouristSettingsPage(UserDTO user)
        {
            InitializeComponent();
            _currentUser = user;

            string currentTheme = App.GetCurrentTheme();
            string currentLanguage = App.GetCurrentLanguage();

            if (currentTheme == "Dark")
                DarkRadio.IsChecked = true;
            else
                LightRadio.IsChecked = true;

            if (currentLanguage == "sr-RS")
                SerbianRadio.IsChecked = true;
            else
                EnglishRadio.IsChecked = true;
        }

        private void Language_Checked(object sender, RoutedEventArgs e)
        {
            var rb = sender as RadioButton;
            if (rb?.Tag == null)
            {
                return;
            }
            string languageCode = rb.Tag.ToString();
            App.ChangeLanguage(languageCode);

            MessageBox.Show($"Language changed to {languageCode}");
        }

        private void Theme_Checked(object sender, RoutedEventArgs e)
        {
            var rb = sender as RadioButton;
            if (rb?.Tag == null)
                return;

            string themeCode = rb.Tag.ToString();
            App.ChangeTheme(themeCode);

            MessageBox.Show($"Theme changed to {themeCode}");
        }
    }
}
