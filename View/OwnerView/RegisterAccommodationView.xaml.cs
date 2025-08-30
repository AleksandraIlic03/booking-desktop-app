using BookingApp.Model;
using BookingApp.Model.OwnerModel;
using BookingApp.Repository;
using BookingApp.Repository.OwnerRepository;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using ModelImage = BookingApp.Model.OwnerModel.Image;

namespace BookingApp.View
{
    public partial class RegisterAccommodationView : UserControl
    {
        private MobileHostWindow _hostWindow;
        private User _user;

        private Type _previousView;

        public RegisterAccommodationView(User user, MobileHostWindow hostWindow, Type previousView)
        {
            InitializeComponent();
            _user = user;
            _hostWindow = hostWindow;
            _previousView = previousView;

        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {

            var signInForm = new SignInForm();
            signInForm.Show();


            Window.GetWindow(this)?.Close();
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            if (_previousView == typeof(AccommodationView))
            {
                _hostWindow.MainContent.Content = new AccommodationView(_user, _hostWindow);
            }
            else if (_previousView == typeof(OwnerView))
            {
                _hostWindow.MainContent.Content = new OwnerView(_user, _hostWindow);
            }
        }

        private void AccommodationButton_Click(object sender, RoutedEventArgs e)
        {
            _hostWindow.MainContent.Content = new AccommodationView(_user, _hostWindow);
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            _hostWindow.MainContent.Content = new OwnerView(_user, _hostWindow);
        }

        private void TextBox_GotFocus(object sender, RoutedEventArgs e)
        {
            if (sender is TextBox box && box.Foreground == Brushes.Gray)
            {
                box.Text = "";
                box.Foreground = Brushes.Black;
            }
        }

        private void TextBox_LostFocus(object sender, RoutedEventArgs e)
        {
            SetPlaceholderIfEmpty(NameBox, "Naziv smeštaja");
            SetPlaceholderIfEmpty(CityBox, "Grad");
            SetPlaceholderIfEmpty(CountryBox, "Država");
            SetPlaceholderIfEmpty(MaxGuestsBox, "Max broj gostiju");
            SetPlaceholderIfEmpty(MinDaysBox, "Min broj dana za rezervaciju");
            SetPlaceholderIfEmpty(CancelDeadlineBox, "Broj dana do otkazivanja (default 1)");
            SetPlaceholderIfEmpty(ImagesBox, "Putanje do slika, odvojene zarezom");
        }

        private void SetPlaceholderIfEmpty(TextBox box, string placeholder)
        {
            if (string.IsNullOrWhiteSpace(box.Text))
            {
                box.Text = placeholder;
                box.Foreground = Brushes.Gray;
            }
        }

        private void SelectImages_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog
            {
                Multiselect = true,
                Filter = "Image files (*.png;*.jpg;*.jpeg)|*.png;*.jpg;*.jpeg"
            };
            if (dlg.ShowDialog() != true) return;

            string[] paths = CopyImagesToProject(dlg.FileNames);
            ImagesBox.Text = string.Join(", ", paths);
            ImagesBox.Foreground = Brushes.Black;
        }

        private string[] CopyImagesToProject(string[] files)
        {
            string projectDir = AppDomain.CurrentDomain.BaseDirectory;
            string relFolder = @"Resources\Images\";
            string destFolder = Path.Combine(projectDir, relFolder);
            if (!Directory.Exists(destFolder)) Directory.CreateDirectory(destFolder);

            string[] relativePaths = new string[files.Length];
            for (int i = 0; i < files.Length; i++)
            {
                string fileName = Path.GetFileName(files[i]);
                string destPath = Path.Combine(destFolder, fileName);
                try { if (!File.Exists(destPath)) File.Copy(files[i], destPath); }
                catch (Exception ex) { MessageBox.Show($"Greška pri kopiranju slike: {ex.Message}"); }
                relativePaths[i] = Path.Combine(relFolder, fileName).Replace("\\", "/");
            }
            return relativePaths;
        }


        private void Submit_Click(object sender, RoutedEventArgs e)
        {
            if (!IsFormValid(out int maxGuests, out int minDays))
            {
                MessageBox.Show("Unesi sve podatke!", "Greška", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            Location location = GetOrCreateLocation(CityBox.Text, CountryBox.Text);
            AccommodationType type = GetSelectedAccommodationType();
            int cancelDeadline = ParseCancelDeadline();
            Accommodation accommodation = SaveAccommodation(location, type, maxGuests, minDays, cancelDeadline);
            SaveImages(accommodation.Id);

            MessageBox.Show("Smeštaj uspešno dodat!");
            _hostWindow.MainContent.Content = new AccommodationView(_user, _hostWindow);
        }

        private bool IsFormValid(out int maxGuests, out int minDays)
        {
            maxGuests = 0; minDays = 0;
            bool IsFilled(TextBox box) => !string.IsNullOrWhiteSpace(box.Text) && box.Foreground != Brushes.Gray;

            if (!IsFilled(NameBox) || !IsFilled(CityBox) || !IsFilled(CountryBox) ||
                !IsFilled(MaxGuestsBox) || !IsFilled(MinDaysBox) ||
                !(ApartmentRadio.IsChecked == true || HouseRadio.IsChecked == true || CabinRadio.IsChecked == true))
                return false;

            if (!int.TryParse(MaxGuestsBox.Text, out maxGuests) || maxGuests <= 0) return false;
            if (!int.TryParse(MinDaysBox.Text, out minDays) || minDays <= 0) return false;

            return true;
        }

        private Location GetOrCreateLocation(string city, string country)
        {
            var repo = new LocationRepository();
            var loc = repo.GetByCityAndCountry(city, country);
            if (loc == null) loc = repo.Save(new Location { City = city, Country = country });
            return loc;
        }

        private AccommodationType GetSelectedAccommodationType()
        {
            string selected = ApartmentRadio.IsChecked == true ? "Apartman" :
                              HouseRadio.IsChecked == true ? "Kuća" : "Koliba";
            return new AccommodationTypeRepository().GetOrCreateByName(selected);
        }

        private int ParseCancelDeadline()
        {
            if (!string.IsNullOrWhiteSpace(CancelDeadlineBox.Text) && CancelDeadlineBox.Foreground != Brushes.Gray &&
                int.TryParse(CancelDeadlineBox.Text, out int days) && days >= 1)
                return days;

            MessageBox.Show("Broj dana do otkazivanja mora biti ceo broj ≥ 1. Koristi se podrazumevana vrednost 1.");
            return 1;
        }

        private Accommodation SaveAccommodation(Location location, AccommodationType type, int maxGuests, int minDays, int cancelDeadline)
        {
            var accommodation = new Accommodation
            {
                Name = NameBox.Text,
                Location = location,
                Type = type,
                MaxGuests = maxGuests,
                MinReservationDays = minDays,
                CancellationDeadLineDays = cancelDeadline,
                OwnerId = _user.Id
            };
            return new AccommodationRepository().Save(accommodation);
        }

        private void SaveImages(int accommodationId)
        {
            if (string.IsNullOrWhiteSpace(ImagesBox.Text) || ImagesBox.Foreground == Brushes.Gray) return;

            var repo = new ImageRepository();
            foreach (string path in ImagesBox.Text.Split(','))
            {
                string trimmed = path.Trim();
                if (!string.IsNullOrEmpty(trimmed)) repo.Save(new ModelImage(trimmed, accommodationId));
            }
        }


        private void ExitButton_Click(object sender, RoutedEventArgs e)
        {
            Window.GetWindow(this)?.Close();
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
