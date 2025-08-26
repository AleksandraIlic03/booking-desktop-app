using BookingApp.Model;
using BookingApp.Model.OwnerModel;
using BookingApp.Repository.OwnerRepository;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;

namespace BookingApp.View
{
    /// <summary>
    /// Interaction logic for AccommodationView.xaml
    /// </summary>
    public partial class AccommodationView : UserControl
    {
        private User _user;
        private MobileHostWindow _hostWindow;
        private AccommodationRepository accommodationRepository = new AccommodationRepository();
        private ImageRepository imageRepository = new ImageRepository();
        private ObservableCollection<Accommodation> _accommodations;
        private DispatcherTimer _imageTimer;

        public AccommodationView(User user, MobileHostWindow hostWindow)
        {
            InitializeComponent();
            _user = user;
            _hostWindow = hostWindow;
            LoadAccommodations();
            StartImageRotationTimer();
        }


        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {

            var signInForm = new SignInForm();
            signInForm.Show();


            Window.GetWindow(this)?.Close();
        }
        private void LoadAccommodations()
        {
            var accommodations = accommodationRepository.GetByOwnerId(_user.Id);

            foreach (var accommodation in accommodations)
            {
                accommodation.Images = imageRepository.GetByAccommodationId(accommodation.Id);
                accommodation.CurrentImageIndex = 0;
            }

            _accommodations = new ObservableCollection<Accommodation>(accommodations);
            AccommodationListPanel.ItemsSource = _accommodations;
        }

        private void StartImageRotationTimer()
        {
            _imageTimer = new DispatcherTimer();
            _imageTimer.Interval = TimeSpan.FromSeconds(5);
            _imageTimer.Tick += ImageTimer_Tick;
            _imageTimer.Start();
        }

        private void StopImageRotationTimer()
        {
            if (_imageTimer != null)
            {
                _imageTimer.Stop();
                _imageTimer.Tick -= ImageTimer_Tick;
            }
        }

        private void ImageTimer_Tick(object sender, EventArgs e)
        {
            if (_accommodations == null) return;

            foreach (var accommodation in _accommodations)
            {
                if (accommodation.Images != null && accommodation.Images.Count > 0)
                {
                    accommodation.CurrentImageIndex = (accommodation.CurrentImageIndex + 1) % accommodation.Images.Count;
                }
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            StopImageRotationTimer();
            _hostWindow.MainContent.Content = new OwnerView(_user,_hostWindow);
        }

        private void ExitButton_Click(object sender, RoutedEventArgs e)
        {
            StopImageRotationTimer();
            Window.GetWindow(this)?.Close();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            StopImageRotationTimer();
            _hostWindow.MainContent.Content = new OwnerView(_user, _hostWindow);
        }

        private void AccommodationButton_Click(object sender, RoutedEventArgs e)
        {
            StopImageRotationTimer();
            _hostWindow.MainContent.Content = new AccommodationView(_user, _hostWindow);
        }

        private void AddAccommodationButton_Click(object sender, RoutedEventArgs e)
        {
            StopImageRotationTimer();
            var registerView = new RegisterAccommodationView(_user, _hostWindow, typeof(AccommodationView));

            _hostWindow.NavigateTo(registerView);
        }

        private void DeleteAccommodation_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            Accommodation accommodation = button?.DataContext as Accommodation;

            if (accommodation != null)
            {
                accommodationRepository.Delete(accommodation);
                LoadAccommodations();
            }
        }

        private void SearchBox_GotFocus(object sender, RoutedEventArgs e)
        {
            var box = sender as TextBox;
            if (box != null && box.Text == "Pretraži...")
            {
                box.Text = "";
                box.Foreground = new SolidColorBrush(Colors.Black);
            }
        }

        private void SearchBox_LostFocus(object sender, RoutedEventArgs e)
        {
            var box = sender as TextBox;
            if (box != null && string.IsNullOrWhiteSpace(box.Text))
            {
                box.Text = "Pretraži...";
                box.Foreground = new SolidColorBrush(Colors.Gray);
            }
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (_accommodations == null) return;

            var query = SearchBox.Text.Trim().ToLower();

            if (string.IsNullOrWhiteSpace(query) || query == "pretraži...")
            {
                AccommodationListPanel.ItemsSource = _accommodations;
                return;
            }

            var filtered = _accommodations.Where(a =>
            {
                string name = a.Name?.ToLower() ?? "";
                string city = a.Location?.City?.ToLower() ?? "";
                string combined = $"{name} {city}";

                return name.Contains(query) || combined.Contains(query);
            }).ToList();

            AccommodationListPanel.ItemsSource = filtered;
        }


        private void PreviousImage_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var accommodation = button?.Tag as Accommodation;
            if (accommodation != null && accommodation.Images != null && accommodation.Images.Count > 0)
            {
                accommodation.CurrentImageIndex = (accommodation.CurrentImageIndex - 1 + accommodation.Images.Count) % accommodation.Images.Count;

                _imageTimer.Stop();
                _imageTimer.Start();
            }
        }

        private void NextImage_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var accommodation = button?.Tag as Accommodation;
            if (accommodation != null && accommodation.Images != null && accommodation.Images.Count > 0)
            {
                accommodation.CurrentImageIndex = (accommodation.CurrentImageIndex + 1) % accommodation.Images.Count;

                _imageTimer.Stop();
                _imageTimer.Start();
            }
        }

        private void HomeButton_Click(object sender, RoutedEventArgs e)
        {
            _hostWindow.MainContent.Content = new OwnerView(_user, _hostWindow);
        }

        private void MenuButton_Click(object sender, RoutedEventArgs e)
        {

            SidebarMenu.Visibility = Visibility.Visible;

            var animation = new System.Windows.Media.Animation.DoubleAnimation
            {
                From = -280,
                To = 0,
                Duration = TimeSpan.FromMilliseconds(300),
                AccelerationRatio = 0.3
            };

            var transform = SidebarMenu.RenderTransform as TranslateTransform;
            if (transform != null)
            {
                transform.BeginAnimation(System.Windows.Media.TranslateTransform.XProperty, animation);
            }
        }


        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            var registerAccommodationView = new RegisterAccommodationView(_user, _hostWindow, typeof(OwnerView));
            _hostWindow.NavigateTo(registerAccommodationView);
        }

        private void HelpButton_Click(object sender, RoutedEventArgs e)
        {
            var helpView = new HelpView(_user, Window.GetWindow(this) as MobileHostWindow);
            (Window.GetWindow(this) as MobileHostWindow).NavigateTo(helpView);
        }

        private void SuggestionsButton_Click(object sender, RoutedEventArgs e)
        {
        }

        private void GeneratePdfButton_Click(object sender, RoutedEventArgs e)
        {

        }

        private void RequestsButton_Click(object sender, RoutedEventArgs e)
        {
            var window = Window.GetWindow(this) as MobileHostWindow;
            if (window != null)
            {
                window.NavigateTo(new RescheduleRequestsView(_user, _hostWindow));
            }
        }

        private void CloseSidebar_Click(object sender, RoutedEventArgs e)
        {
            SidebarMenu.Visibility = Visibility.Collapsed;
        }


        private void RateGuestsButton_Click(object sender, RoutedEventArgs e)
        {
            var window = Window.GetWindow(this) as MobileHostWindow;
            if (window != null)
            {
                window.NavigateTo(new GuestRatingView(_user, _hostWindow));
            }
        }



    }
}
