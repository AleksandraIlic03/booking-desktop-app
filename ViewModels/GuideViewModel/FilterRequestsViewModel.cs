using BookingApp.Utill;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace BookingApp.ViewModels.GuideViewModel
{
    public class FilterRequestsViewModel : INotifyPropertyChanged
    {
        private string _city;
        private string _country;
        private CultureInfo _language;
        private int? _capacity;
        private DateTime? _startDate;
        private DateTime? _endDate;

        public string City
        {
            get => _city;
            set { _city = value; OnPropertyChanged(nameof(City)); ValidateCityCountry(); }
        }

        public string Country
        {
            get => _country;
            set { _country = value; OnPropertyChanged(nameof(Country)); ValidateCityCountry(); }
        }

        public CultureInfo Language
        {
            get => _language;
            set { _language = value; OnPropertyChanged(nameof(Language)); }
        }

        public int? Capacity
        {
            get => _capacity;
            set { _capacity = value; OnPropertyChanged(nameof(Capacity)); ValidateCapacity(); }
        }

        public DateTime? StartDate
        {
            get => _startDate;
            set { _startDate = value; OnPropertyChanged(nameof(StartDate)); ValidateDates(); }
        }

        public DateTime? EndDate
        {
            get => _endDate;
            set { _endDate = value; OnPropertyChanged(nameof(EndDate)); ValidateDates(); }
        }

        public ObservableCollection<CultureInfo> Languages { get; set; }

        // Validation properties
        public string CityCountryError { get; private set; }
        public string DateError { get; private set; }
        public string CapacityError { get; private set; }

        // Commands
        public ICommand SaveCommand { get; set; }

        public RelayCommand<object> CloseCommand { get; set; }

        public event Action<FilterRequestsViewModel> FilterApplied;

        public FilterRequestsViewModel()
        {
            LoadLanguages();

            SaveCommand = new RelayCommand<object>(_ =>
            {
                ValidateAll();
                if (string.IsNullOrEmpty(CityCountryError) &&
                    string.IsNullOrEmpty(DateError) &&
                    string.IsNullOrEmpty(CapacityError))
                {
                    FilterApplied?.Invoke(this);
                }
            });
            CloseCommand = new RelayCommand<object>(_ =>
            {
                var window = Application.Current.Windows
                             .OfType<Window>()
                             .FirstOrDefault(w => w.DataContext == this);
                window?.Close();
            });
        }

        private void LoadLanguages()
        {
            Languages = new ObservableCollection<CultureInfo>(
                CultureInfo.GetCultures(CultureTypes.SpecificCultures)
                    .GroupBy(c => c.TwoLetterISOLanguageName)
                    .Select(g => g.First())
                    .OrderBy(c => c.EnglishName)
            );
        }
        private void ValidateAll()
        {
            ValidateCityCountry();
            ValidateDates();
            ValidateCapacity();
        }

        private void ValidateCityCountry()
        {
            if (!string.IsNullOrWhiteSpace(City) && string.IsNullOrWhiteSpace(Country))
            {
                CityCountryError = "If city is entered, country must also be entered.";
            }
            else if (string.IsNullOrWhiteSpace(City) && !string.IsNullOrWhiteSpace(Country))
            {
                CityCountryError = "If country is entered, city must also be entered.";
            }
            else
            {
                CityCountryError = null;
            }
            OnPropertyChanged(nameof(CityCountryError));
        }

        private void ValidateDates()
        {
            if ((StartDate.HasValue && !EndDate.HasValue) ||
                (!StartDate.HasValue && EndDate.HasValue))
            {
                DateError = "Both start and end dates must be filled or empty.";
            }
            else if (StartDate.HasValue && EndDate.HasValue && EndDate < StartDate)
            {
                DateError = "End date cannot be before start date.";
            }
            else
            {
                DateError = null;
            }
            OnPropertyChanged(nameof(DateError));
        }

        private void ValidateCapacity()
        {
            if (Capacity.HasValue && Capacity <= 0)
            {
                CapacityError = "Capacity must be a positive number.";
            }
            else
            {
                CapacityError = null;
            }
            OnPropertyChanged(nameof(CapacityError));
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
