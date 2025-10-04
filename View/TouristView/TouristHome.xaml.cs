using BookingApp.Localization;
using BookingApp.Model;
using BookingApp.Repository;
using BookingApp.View.TouristView;
using BookingApp.View.TouristView.Tabs._4_Settings;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace BookingApp.View
{
    /// <summary>
    /// Interaction logic for TouristHome.xaml
    /// </summary>
    public partial class TouristHome : Window, INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        public UserDTO LoggedInUser { get; set; }
        private App App => (App)Application.Current;

        private string _titleLabel;
        public string TitleLabel
        {
            get => _titleLabel;
            set
            {
                if (_titleLabel != value)
                {
                    _titleLabel = value;
                    OnPropertyChanged(nameof(TitleLabel));
                }
            }
        }

        public string WelcomeText => App.GetCurrentLanguage() == "en-US" ? $"Welcome, {LoggedInUser.Username}!" : $"Dobrodošli, {LoggedInUser.Username}!";

        public TouristHome(UserDTO user)
        {
            InitializeComponent();
            DataContext = this;
            LoggedInUser = user;
            SelectedTab.Navigate(new TourSearch(LoggedInUser));
            TitleLabel = TranslationSource.Instance["TourSearch"];
            SelectedTab.Navigated += SelectedTab_Navigated;
            UpdateTitleLabel();
            SetStatusBarClock();
        }

        private void SelectedTab_Navigated(object sender, NavigationEventArgs e)
        {
            UpdateTitleLabel();
        }

        public void UpdateTitleLabel()
        {
            var currentPage = SelectedTab.Content;
            if (currentPage is TourSearch)
            {
                TitleLabel = TranslationSource.Instance["TourSearch"];
            }
            else if (currentPage is MyTourReservations)
            {
                TitleLabel = TranslationSource.Instance["TourReservations"];
            }
            else if (currentPage is TouristNotificationPage)
            {
                TitleLabel = TranslationSource.Instance["Notifications"];
            }
            else if (currentPage is SpecialRequestsPage)
            {
                TitleLabel = TranslationSource.Instance["SpecialRequests"];
            }   
            else if (currentPage is TouristSettingsPage)
            {
                TitleLabel = TranslationSource.Instance["Settings"];
            }
        }

        private void SetStatusBarClock()
        {
            UpdateClock();

            var timer = new DispatcherTimer(new TimeSpan(0, 0, 1), DispatcherPriority.Normal,
                (s, e) => UpdateClock(), this.Dispatcher);
        }

        private void UpdateClock()
        {
            this.dateAndTime.Content = DateTime.Now.ToString("HH:mm │ dd.MM.yyyy.");
        }

        private void TitleBar_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton == MouseButton.Left)
                this.DragMove();
        }

        public void ButtonMinimize(object sender, RoutedEventArgs e)
        {
            this.WindowState = WindowState.Minimized;
        }

        public void ButtonClose(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        public void ButtonResize(object sender, RoutedEventArgs e)
        {
            this.WindowState = this.WindowState == WindowState.Maximized
                ? WindowState.Normal
                : WindowState.Maximized;
        }

        private void SearchTours_Click(object sender, RoutedEventArgs e)
        {
            SelectedTab.Navigate(new TourSearch(LoggedInUser));
        }

        private void TourReservations_Click(object sender, RoutedEventArgs e)
        {
            SelectedTab.Navigate(new MyTourReservations(LoggedInUser));
        }

        private void Notifications_Click(object sender, RoutedEventArgs e)
        {
            SelectedTab.Navigate(new TouristNotificationPage());
        }

        private void SpecialRequests_Click(object sender, RoutedEventArgs e)
        {
            SelectedTab.Navigate(new SpecialRequestsPage(LoggedInUser));
        }

        private void Settings_Click(object sender, RoutedEventArgs e)
        {
            SelectedTab.Navigate(new TouristSettingsPage(LoggedInUser));
        }

        private void LogOut_Click(object sender, RoutedEventArgs e)
        {
            SignInForm signInForm = new SignInForm();
            signInForm.Show();
            Close();
        }
    }
}
