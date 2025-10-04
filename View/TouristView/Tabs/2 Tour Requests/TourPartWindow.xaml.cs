using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Globalization;
using System.ComponentModel;

namespace BookingApp.View.TouristView.ComplexTourRequest
{
    /// <summary>
    /// Interaction logic for TourPartWindow.xaml
    /// </summary>
    public partial class TourPartWindow : Window, INotifyPropertyChanged
    {
        // Kolekcija turista prikazana u DataGrid-u
        public ObservableCollection<TouristInfo> Tourists { get; } = new ObservableCollection<TouristInfo>();

        // Kolekcija jezika za ComboBox
        public ObservableCollection<CultureInfo> Languages { get; } = new ObservableCollection<CultureInfo>(
            CultureInfo.GetCultures(CultureTypes.SpecificCultures));

        private CultureInfo _selectedLanguage;
        public CultureInfo SelectedLanguage
        {
            get => _selectedLanguage;
            set
            {
                _selectedLanguage = value;
                OnPropertyChanged(nameof(SelectedLanguage));
            }
        }

        public TourPartData PartData { get; private set; }

        public TourPartWindow(TourPartData existingData = null)
        {
            InitializeComponent();
            TouristsDataGrid.ItemsSource = Tourists;
            this.DataContext = this; // Postavi DataContext za binding jezika

            if (existingData != null)
            {
                LoadPartData(existingData);
            }
        }

        private void AddTourist_Click(object sender, RoutedEventArgs e)
        {
            string first = FirstNameBox.Text?.Trim();
            string last = LastNameBox.Text?.Trim();
            string ageText = AgeBox.Text?.Trim();
            string phone = PhoneBox.Text?.Trim();

            if (string.IsNullOrEmpty(first) || string.IsNullOrEmpty(last))
            {
                MessageBox.Show("Please enter first and last name.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(ageText, out int age) || age <= 0)
            {
                MessageBox.Show("Please enter a valid age.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var t = new TouristInfo
            {
                FirstName = first,
                LastName = last,
                Age = age,
                Phone = phone
            };

            Tourists.Add(t);

            // očisti input polja
            FirstNameBox.Text = LastNameBox.Text = AgeBox.Text = PhoneBox.Text = string.Empty;
        }

        private void RemoveTourist_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.DataContext is TouristInfo info)
            {
                Tourists.Remove(info);
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            PartData = GetPartData();
            this.DialogResult = true;
            this.Close();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }

        /// <summary>
        /// Vraća sve podatke unesene u ovaj deo (model za dalje skladištenje).
        /// </summary>
        private TourPartData GetPartData()
        {
            return new TourPartData
            {
                City = CityBox.Text?.Trim(),
                Country = CountryBox.Text?.Trim(),
                Language = SelectedLanguage?.EnglishName, // Čuvamo EnglishName jezika
                Description = DescriptionBox.Text?.Trim(),
                Earliest = EarliestDatePicker.SelectedDate,
                Latest = LatestDatePicker.SelectedDate,
                Tourists = Tourists.ToList()
            };
        }

        /// <summary>
        /// Opcionalno: postavi vrednosti (ako treba učitavanje iz modela, npr. za edit).
        /// </summary>
        private void LoadPartData(TourPartData data)
        {
            if (data == null) return;
            CityBox.Text = data.City;
            CountryBox.Text = data.Country;
            // Pronađi CultureInfo na osnovu EnglishName
            SelectedLanguage = Languages.FirstOrDefault(l => l.EnglishName == data.Language);
            DescriptionBox.Text = data.Description;
            EarliestDatePicker.SelectedDate = data.Earliest;
            LatestDatePicker.SelectedDate = data.Latest;

            Tourists.Clear();
            foreach (var t in data.Tourists ?? Enumerable.Empty<TouristInfo>())
                Tourists.Add(new TouristInfo { FirstName = t.FirstName, LastName = t.LastName, Age = t.Age, Phone = t.Phone });
        }

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public event PropertyChangedEventHandler PropertyChanged;
    }

    // Pomoćne klase - po potrebi premesti u poseban fajl/model folder
    public class TouristInfo
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int Age { get; set; }
        public string Phone { get; set; }
    }

    public class TourPartData
    {
        public string City { get; set; }
        public string Country { get; set; }
        public string Language { get; set; } // Čuva EnglishName iz CultureInfo
        public string Description { get; set; }
        public DateTime? Earliest { get; set; }
        public DateTime? Latest { get; set; }
        public System.Collections.Generic.List<TouristInfo> Tourists { get; set; } = new System.Collections.Generic.List<TouristInfo>();
    }
}