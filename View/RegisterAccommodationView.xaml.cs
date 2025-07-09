using BookingApp.Model;
using BookingApp.Repository;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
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
using ModelImage = BookingApp.Model.Image;

namespace BookingApp.View
{
    /// <summary>
    /// Interaction logic for RegisterAccommodationView.xaml
    /// </summary>
    public partial class RegisterAccommodationView : UserControl
    {

        private MobileHostWindow _hostWindow;
        private User _user;

        public RegisterAccommodationView(User user, MobileHostWindow hostWindow)
        {
            InitializeComponent();
            _user = user;
            _hostWindow = hostWindow;
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            _hostWindow.MainContent.Content = new AccommodationView(_user, _hostWindow);
        }


        private void AccommodationButton_Click(object sender, RoutedEventArgs e)
        {
            _hostWindow.MainContent.Content=new AccommodationView(_user,_hostWindow);
        }


        private void Button_Click(object sender, RoutedEventArgs e)
        {
            _hostWindow.MainContent.Content = new OwnerView(_user);
        }


        private void TextBox_GotFocus(object sender, RoutedEventArgs e)
        {
            TextBox box = sender as TextBox;
            if (box.Foreground == Brushes.Gray)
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





        private string CopyImageToProjectFolder(string originalFilePath)
        {
            string imagesFolder = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "Images");
            if (!System.IO.Directory.Exists(imagesFolder))
            {
                System.IO.Directory.CreateDirectory(imagesFolder);
            }

            string fileName = System.IO.Path.GetFileName(originalFilePath);
            string destPath = System.IO.Path.Combine(imagesFolder, fileName);

            int count = 1;
            string fileNameOnly = System.IO.Path.GetFileNameWithoutExtension(fileName);
            string extension = System.IO.Path.GetExtension(fileName);
            while (System.IO.File.Exists(destPath))
            {
                string tempFileName = $"{fileNameOnly}({count++}){extension}";
                destPath = System.IO.Path.Combine(imagesFolder, tempFileName);
            }

            System.IO.File.Copy(originalFilePath, destPath);

           
            return "Images/" + System.IO.Path.GetFileName(destPath);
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
               
                string paths = string.Join(", ", dlg.FileNames);
                ImagesBox.Text = paths;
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
                  TypeBox.SelectedItem != null))
            {
                MessageBox.Show("Unesi sve podatke!", "Greška", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }


            LocationRepository locationRepository = new LocationRepository();
            AccommodationTypeRepository typeRepository = new AccommodationTypeRepository();
            AccommodationRepository accommodationRepository = new AccommodationRepository();
            ImageRepository imageRepository = new ImageRepository();

            // Validacija i pronalaženje lokacije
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

            // Validacija i pronalaženje tipa smeštaja
            string selectedTypeName = (TypeBox.SelectedItem as ComboBoxItem)?.Content.ToString();
            AccommodationType type = typeRepository.GetAll().FirstOrDefault(t => t.Name == selectedTypeName);
            if (type == null)
            {
                type = new AccommodationType
                {
                    Name = selectedTypeName
                };
                type = typeRepository.Save(type);
            }

            // Validacija za CancelDeadlineBox
            int cancelDeadlineDays = 1; // podrazumevana vrednost

            if (!string.IsNullOrWhiteSpace(CancelDeadlineBox.Text) &&
                CancelDeadlineBox.Foreground != Brushes.Gray) // izbegava placeholder tekst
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

            // Kreiranje i čuvanje smeštaja
            Accommodation accommodation = new Accommodation
            {
                Name = NameBox.Text,
                Location = location,
                Type = type,
                MaxGuests = int.Parse(MaxGuestsBox.Text),
                MinReservationDays = int.Parse(MinDaysBox.Text),
                CancellationDeadLineDays = cancelDeadlineDays,
                OwnerId = _user.Id
            };

            accommodation = accommodationRepository.Save(accommodation);

            // Čuvanje slika
            string[] imagePaths = ImagesBox.Text.Split(',');

            foreach (string path in imagePaths)
            {
                string trimmedPath = path.Trim();
                if (!string.IsNullOrEmpty(trimmedPath))
                {
                    ModelImage image = new ModelImage(trimmedPath, accommodation.Id);
                    imageRepository.Save(image);
                }
            }

            MessageBox.Show("Smeštaj uspešno dodat!");

            _hostWindow.MainContent.Content = new AccommodationView(_user, _hostWindow);
        }

        private void ExitButton_Click(object sender, RoutedEventArgs e)
        {
            Window.GetWindow(this)?.Close();
        }


       



    }
}
