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
            if (string.IsNullOrWhiteSpace(NameBox.Text))
            {
                NameBox.Text = "Naziv smeštaja";
                NameBox.Foreground = Brushes.Gray;
            }

            if (string.IsNullOrWhiteSpace(CityBox.Text))
            {
                CityBox.Text = "Grad";
                CityBox.Foreground = Brushes.Gray;
            }

            if (string.IsNullOrWhiteSpace(CountryBox.Text))
            {
                CountryBox.Text = "Država";
                CountryBox.Foreground = Brushes.Gray;
            }

            if (string.IsNullOrWhiteSpace(MaxGuestsBox.Text))
            {
                MaxGuestsBox.Text = "Max broj gostiju";
                MaxGuestsBox.Foreground = Brushes.Gray;
            }

            if (string.IsNullOrWhiteSpace(MinDaysBox.Text))
            {
                MinDaysBox.Text = "Min broj dana za rezervaciju";
                MinDaysBox.Foreground = Brushes.Gray;
            }

            if (string.IsNullOrWhiteSpace(CancelDeadlineBox.Text))
            {
                CancelDeadlineBox.Text = "Broj dana do otkazivanja (default 1)";
                CancelDeadlineBox.Foreground = Brushes.Gray;
            }

            if (string.IsNullOrWhiteSpace(ImagesBox.Text))
            {
                ImagesBox.Text = "Putanje do slika, odvojene zarezom";
                ImagesBox.Foreground = Brushes.Gray;
            }
        }

        private void SelectImages_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog
            {
                Multiselect = true,
                Filter = "Image files (*.png;*.jpg;*.jpeg)|*.png;*.jpg;*.jpeg"
            };

            bool? result = dlg.ShowDialog();

            if (result == true)
            {
                string projectDirectory = AppDomain.CurrentDomain.BaseDirectory;
                string relativeFolder = @"Resources\Images\";
                string destinationFolder = System.IO.Path.Combine(projectDirectory, relativeFolder);

                if (!Directory.Exists(destinationFolder))
                    Directory.CreateDirectory(destinationFolder);

                string[] relativePaths = new string[dlg.FileNames.Length];

                for (int i = 0; i < dlg.FileNames.Length; i++)
                {
                    string originalPath = dlg.FileNames[i];
                    string fileName = System.IO.Path.GetFileName(originalPath);
                    string destinationPath = System.IO.Path.Combine(destinationFolder, fileName);

                    try
                    {
                        if (!File.Exists(destinationPath))
                            File.Copy(originalPath, destinationPath);

                        relativePaths[i] = System.IO.Path.Combine(relativeFolder, fileName).Replace("\\", "/");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Greška pri kopiranju slike: {ex.Message}");
                    }
                }

                ImagesBox.Text = string.Join(", ", relativePaths);
                ImagesBox.Foreground = Brushes.Black;
            }
        }

        private void Submit_Click(object sender, RoutedEventArgs e)
        {
            bool IsFilled(TextBox box) =>
                !string.IsNullOrWhiteSpace(box.Text) && box.Foreground != Brushes.Gray;

            if (!(IsFilled(NameBox) &&
                  IsFilled(CityBox) &&
                  IsFilled(CountryBox) &&
                  IsFilled(MaxGuestsBox) && int.TryParse(MaxGuestsBox.Text, out int maxGuests) && maxGuests > 0 &&
                  IsFilled(MinDaysBox) && int.TryParse(MinDaysBox.Text, out int minDays) && minDays > 0 &&
                  (ApartmentRadio.IsChecked == true || HouseRadio.IsChecked == true || CabinRadio.IsChecked == true)))
            {
                MessageBox.Show("Unesi sve podatke!", "Greška", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            LocationRepository locationRepository = new LocationRepository();
            AccommodationTypeRepository typeRepository = new AccommodationTypeRepository();
            AccommodationRepository accommodationRepository = new AccommodationRepository();

            Location location = locationRepository.GetByCityAndCountry(CityBox.Text, CountryBox.Text);
            if (location == null)
            {
                location = new Location
                {
                    City = CityBox.Text,
                    Country = CountryBox.Text
                };
                location = locationRepository.Save(location);
            }

            string selectedTypeName = null;
            if (ApartmentRadio.IsChecked == true) selectedTypeName = "Apartman";
            else if (HouseRadio.IsChecked == true) selectedTypeName = "Kuća";
            else if (CabinRadio.IsChecked == true) selectedTypeName = "Koliba";

            AccommodationType type = typeRepository.GetOrCreateByName(selectedTypeName);

            int cancelDeadlineDays = 1;

            if (!string.IsNullOrWhiteSpace(CancelDeadlineBox.Text) &&
                CancelDeadlineBox.Foreground != Brushes.Gray)
            {
                bool parseOk = int.TryParse(CancelDeadlineBox.Text, out int parsedValue);
                if (parseOk && parsedValue >= 1)
                {
                    cancelDeadlineDays = parsedValue;
                }
                else
                {
                    MessageBox.Show("Broj dana do otkazivanja mora biti ceo broj veći ili jednak 1. Koristi se podrazumevana vrednost 1.");
                }
            }

            Accommodation accommodation = new Accommodation
            {
                Name = NameBox.Text,
                Location = location,
                Type = type,
                MaxGuests = maxGuests,
                MinReservationDays = minDays,
                CancellationDeadLineDays = cancelDeadlineDays,
                OwnerId = _user.Id
            };

            accommodation = accommodationRepository.Save(accommodation);

            if (!string.IsNullOrWhiteSpace(ImagesBox.Text) && ImagesBox.Foreground != Brushes.Gray)
            {
                string[] imagePaths = ImagesBox.Text.Split(',');

                ImageRepository imageRepository = new ImageRepository();

                foreach (string path in imagePaths)
                {
                    string trimmedPath = path.Trim();
                    if (!string.IsNullOrEmpty(trimmedPath))
                    {
                        ModelImage image = new ModelImage(trimmedPath, accommodation.Id);
                        imageRepository.Save(image);
                    }
                }
            }

            MessageBox.Show("Smeštaj uspešno dodat!");

            _hostWindow.MainContent.Content = new AccommodationView(_user, _hostWindow);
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
