using BookingApp.DTO;
using BookingApp.Model;
using BookingApp.Repository.OwnerRepository;
using BookingApp.DTO;
using BookingApp.DTO.OwnerDTO;
using System;
using System.Windows;
using System.Windows.Controls;

namespace BookingApp.View
{
    public partial class AccommodationDetailsView : UserControl
    {
        private User _user;
        private MobileHostWindow _hostWindow;
        private AccommodationDTO _accommodation;
        private AccommodationRepository accommodationRepository = new AccommodationRepository();

        public AccommodationDetailsView(User user, MobileHostWindow hostWindow, AccommodationDTO accommodation)
        {
            InitializeComponent();

            _user = user;
            _hostWindow = hostWindow;
            _accommodation = accommodation;

            _accommodation.InitializeImages();

            DataContext = _accommodation;

            // Prikaz prve slike
            if (_accommodation.CurrentImage != null)
            {
                AccommodationImage.Source = _accommodation.CurrentBitmapImage;
            }
        }

        private void PreviousImageButton_Click(object sender, RoutedEventArgs e)
        {
            _accommodation.ShowPreviousImage();
            AccommodationImage.Source = _accommodation.CurrentBitmapImage;
        }

        private void NextImageButton_Click(object sender, RoutedEventArgs e)
        {
            _accommodation.ShowNextImage();
            AccommodationImage.Source = _accommodation.CurrentBitmapImage;
        }

        private void NavigateButton_Click(object sender, RoutedEventArgs e)
        {
           
            _hostWindow.MainContent.Content = new AccommodationView(_user, _hostWindow);
        }

        private void DeleteAccommodation_Click(object sender, RoutedEventArgs e)
        {
            if (_accommodation == null) return;

            var result = MessageBox.Show($"Da li ste sigurni da želite da obrišete smeštaj '{_accommodation.Name}'?",
                                         "Potvrda brisanja", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (result != MessageBoxResult.Yes) return;

            try
            {
                accommodationRepository.DeleteById(_accommodation.Id);

                if (_accommodation.Images != null)
                {
                    foreach (var img in _accommodation.Images)
                    {
                        if (System.IO.File.Exists(img.Path))
                            System.IO.File.Delete(img.Path);
                    }
                }

            
                MessageBox.Show("Smeštaj je uspešno obrisan.", "Obrisano", MessageBoxButton.OK, MessageBoxImage.Information);
                _hostWindow.MainContent.Content = new AccommodationView(_user, _hostWindow);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška prilikom brisanja: {ex.Message}", "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Statistika_Click(object sender, RoutedEventArgs e)
        {
            _hostWindow.MainContent.Content = new AccommodationStatisticsView(_user, _hostWindow);
        }




    }
}
