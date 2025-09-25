using BookingApp.DTO.TouristDTO;
using BookingApp.Localization;
using BookingApp.Model;
using BookingApp.Model.TouristModel;
using BookingApp.Repository.TouristRepository;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;

namespace BookingApp.ViewModels.TouristViewModel
{
    public class SpecialRequestFormViewModel : INotifyPropertyChanged
    {
        private readonly SpecialTourRequestRepository _repository = new();
        public UserDTO LoggedInUser { get; }
        public ObservableCollection<TouristInfoDTO> Tourists { get; } = new();

        public ObservableCollection<CultureInfo> Languages { get; }

        public SpecialRequestFormViewModel(UserDTO user)
        {
            LoggedInUser = user;
            Languages = new ObservableCollection<CultureInfo>(
                CultureInfo.GetCultures(CultureTypes.SpecificCultures));
            EarliestDate = DateTime.Now;
            LatestDate = DateTime.Now;
        }

        private string _city;
        public string City { get => _city; set { _city = value; OnPropertyChanged(); } }

        private string _country;
        public string Country { get => _country; set { _country = value; OnPropertyChanged(); } }

        private CultureInfo _selectedLanguage;
        public CultureInfo SelectedLanguage { get => _selectedLanguage; set { _selectedLanguage = value; OnPropertyChanged(); } }

        private string _description;
        public string Description { get => _description; set { _description = value; OnPropertyChanged(); } }

        public DateTime EarliestDate { get; set; }
        public DateTime LatestDate { get; set; }

        private string _firstName;
        public string FirstName { get => _firstName; set { _firstName = value; OnPropertyChanged(); } }

        private string _lastName;
        public string LastName { get => _lastName; set { _lastName = value; OnPropertyChanged(); } }

        private string _phoneNumber;
        public string PhoneNumber { get => _phoneNumber; set { _phoneNumber = value; OnPropertyChanged(); } }

        private string _age;
        public string Age { get => _age; set { _age = value; OnPropertyChanged(); } }

        private TouristInfoDTO _selectedTourist;
        public TouristInfoDTO SelectedTourist { get => _selectedTourist; set { _selectedTourist = value; OnPropertyChanged(); } }

        public void AddTourist()
        {
            if (string.IsNullOrWhiteSpace(FirstName) || string.IsNullOrWhiteSpace(LastName) ||
                string.IsNullOrWhiteSpace(PhoneNumber) || string.IsNullOrWhiteSpace(Age))
            {
                MessageBox.Show(TranslationSource.Instance["FillFields"], TranslationSource.Instance["Warning"], MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!long.TryParse(PhoneNumber, out _) || !int.TryParse(Age, out _))
            {
                MessageBox.Show(TranslationSource.Instance["MustBeNumeric"], TranslationSource.Instance["InvalidInput"], MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            Tourists.Add(new TouristInfoDTO(new TouristInfo(FirstName, LastName, PhoneNumber, Age)));
            FirstName = LastName = PhoneNumber = Age = string.Empty;
        }

        public void RemoveTourist()
        {
            if (SelectedTourist != null)
                Tourists.Remove(SelectedTourist);
            else
                MessageBox.Show(TranslationSource.Instance["SelectRemoveTourist"], TranslationSource.Instance["NoSelection"], MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        public void ReserveTour(Window owner)
        {
            if (string.IsNullOrWhiteSpace(City) || string.IsNullOrWhiteSpace(Country) ||
                string.IsNullOrWhiteSpace(Description) || SelectedLanguage == null)
            {
                MessageBox.Show(TranslationSource.Instance["FillFields"]);
                return;
            }
            if (Tourists.Count == 0)
            {
                MessageBox.Show(TranslationSource.Instance["LeastOneTourist"]);
                return;
            }

            var reservation = new SpecialTourRequest(
                new Location(City, Country),
                Description,
                SelectedLanguage,
                Tourists.Select(t => t.ToModel()).ToList(),
                EarliestDate,
                LatestDate);

            _repository.Save(reservation);
            MessageBox.Show(TranslationSource.Instance["SuccessReservation"]);
        }

        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string n = "") =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(n));
    }
}
