using BookingApp.DTO.GuideDTO;
using BookingApp.DTO.TouristDTO;
using BookingApp.DTO.OwnerDTO;
using BookingApp.Model;
using BookingApp.Model.TouristModel;
using BookingApp.Repository.TouristRepository;
using BookingApp.Utill;
using BookingApp.View;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Windows.Input;

namespace BookingApp.ViewModels.GuideViewModel
{
    public class RequestStatisticsViewModel : INotifyPropertyChanged, IKeyboardShortcuts
    {
        private string _city;
        private string _country;
        private CultureInfo _language;
        private int? _selectedYear;

        public string City
        {
            get => _city;
            set
            {
                _city = value;
                OnPropertyChanged(nameof(City));
            }
        }

        public string Country
        {
            get => _country;
            set
            {
                _country = value;
                OnPropertyChanged(nameof(Country));
            }
        }

        public CultureInfo Language
        {
            get => _language;
            set
            {
                _language = value;
                OnPropertyChanged(nameof(Language));
            }
        }

        public string SelectedYearString
        {
            get => _selectedYearString;
            set
            {
                _selectedYearString = value;
                OnPropertyChanged(nameof(SelectedYearString));
                SelectedYear = value == "All time" ? (int?)null : int.Parse(value);
            }
        }
        private int? SelectedYear { get; set; }

        private string _selectedYearString;

        public ObservableCollection<RequestStatsRow> DisplayedStats { get; set; } = new ObservableCollection<RequestStatsRow>();
        public ObservableCollection<CultureInfo> Languages { get; set; }
        public ObservableCollection<string> Years { get; set; }

        private ObservableCollection<BookingApp.DTO.TouristDTO.TourRequestDTO> _allRequests;
        public ObservableCollection<BookingApp.DTO.TouristDTO.TourRequestDTO> FilteredRequests { get; set; }

        private readonly TourRequestRepository _tourRequestRepository;

        private BookingApp.DTO.TouristDTO.TourRequestDTO _selectedRequest;
        public BookingApp.DTO.TouristDTO.TourRequestDTO SelectedRequest
        {
            get => _selectedRequest;
            set { _selectedRequest = value; OnPropertyChanged(nameof(SelectedRequest)); UpdateDetail(); }
        }

        private string _location;
        public string Location { get => _location; set { _location = value; OnPropertyChanged(nameof(Location)); } }

        private string _languageDetail;
        public string LanguageDetail { get => _languageDetail; set { _languageDetail = value; OnPropertyChanged(nameof(LanguageDetail)); } }

        private LocationDTO _mostPopularLocation;
        public LocationDTO MostPopularLocation
        {
            get => _mostPopularLocation;
            set
            {
                _mostPopularLocation = value;
                OnPropertyChanged(nameof(MostPopularLocation));
                CreateTourCommand?.RaiseCanExecuteChanged();
            }
        }


        private CultureInfo _mostPopularLanguage;
        public CultureInfo MostPopularLanguage
        {
            get => _mostPopularLanguage;
            set
            {
                _mostPopularLanguage = value;
                OnPropertyChanged(nameof(MostPopularLanguage));
                CreateTourCommand?.RaiseCanExecuteChanged();
            }
        }



        public RelayCommand<object> ShowStatsCommand { get; set; }
        public RelayCommand<object> CreateTourCommand { get; set; }

        public RequestStatisticsViewModel()
        {
            _tourRequestRepository = new TourRequestRepository();
            _allRequests = new ObservableCollection<BookingApp.DTO.TouristDTO.TourRequestDTO>(
                _tourRequestRepository.GetAll().Select(r => BookingApp.DTO.TouristDTO.TourRequestDTO.FromModel(r)).OrderByDescending(r => r.StartDateRange)
            );
            CalculateStatistics();
            FilteredRequests = new ObservableCollection<BookingApp.DTO.TouristDTO.TourRequestDTO>(_allRequests);

            Languages = new ObservableCollection<CultureInfo>(
                CultureInfo.GetCultures(CultureTypes.SpecificCultures)
                    .GroupBy(c => c.TwoLetterISOLanguageName)
                    .Select(g => g.First())
                    .OrderBy(c => c.EnglishName)
            );

            Years = new ObservableCollection<string>();
            Years.Add("All time");
            foreach (var y in _allRequests
                .Select(r => r.CreatedAt.Year)
                .Distinct()
                .OrderByDescending(y => y))
            {
                Years.Add(y.ToString());
            }

            SelectedYearString = "All time";

            ShowStatsCommand = new RelayCommand<object>(_ => ApplyFilter());
            CreateTourCommand = new RelayCommand<object>(
                execute => CreateTour(),
                canExecute => CanCreateTour()
            );
        }

        private void CalculateStatistics()
        {
            var lastYearRequests = _allRequests
                .Where(r => r.CreatedAt >= DateTime.Now.AddYears(-1))
                .ToList();

            var popularLoc = lastYearRequests
                .GroupBy(r => r.Location)
                .OrderByDescending(g => g.Count())
                .FirstOrDefault();
            MostPopularLocation = popularLoc?.Key ?? new LocationDTO { City = "N/A", Country = "N/A" };

            var popularLang = lastYearRequests
                .GroupBy(r => r.Language)
                .OrderByDescending(g => g.Count())
                .FirstOrDefault();
            MostPopularLanguage = popularLang?.Key ?? CultureInfo.InvariantCulture;

            OnPropertyChanged(nameof(MostPopularLocation));
            OnPropertyChanged(nameof(MostPopularLanguage));
        }

        private void ApplyFilter()
        {
            if ((!string.IsNullOrEmpty(City) && string.IsNullOrEmpty(Country)) ||
                (string.IsNullOrEmpty(City) && !string.IsNullOrEmpty(Country)))
            {
                return;
            }

            var filtered = _allRequests.Where(r =>
                ((string.IsNullOrEmpty(City) && string.IsNullOrEmpty(Country)) ||
                 (r.Location.City.Equals(City, StringComparison.OrdinalIgnoreCase) &&
                  r.Location.Country.Equals(Country, StringComparison.OrdinalIgnoreCase))) &&
                (Language == null || r.Language.TwoLetterISOLanguageName == Language.TwoLetterISOLanguageName)
            );

            FilteredRequests.Clear();
            foreach (var r in filtered)
                FilteredRequests.Add(r);

            DisplayedStats.Clear();
            if (SelectedYear.HasValue)
            {
                var monthly = filtered
                    .Where(r => r.CreatedAt.Year == SelectedYear.Value)
                    .GroupBy(r => r.CreatedAt.Month)
                    .OrderBy(g => g.Key)
                    .Select(g => new RequestStatsRow
                    {
                        Period = CultureInfo.CurrentCulture.DateTimeFormat.GetAbbreviatedMonthName(g.Key),
                        Count = g.Count()
                    });

                foreach (var row in monthly)
                    DisplayedStats.Add(row);
            }
            else
            {
                var yearly = filtered
                    .GroupBy(r => r.CreatedAt.Year)
                    .OrderBy(g => g.Key)
                    .Select(g => new RequestStatsRow
                    {
                        Period = g.Key.ToString(),
                        Count = g.Count()
                    });

                foreach (var row in yearly)
                    DisplayedStats.Add(row);
            }
        }

        private bool CanCreateTour()
        {
            return MostPopularLocation != null &&
                   MostPopularLocation.City != "N/A" &&
                   MostPopularLocation.Country != "N/A" &&
                   MostPopularLanguage != null &&
                   !MostPopularLanguage.Equals(CultureInfo.InvariantCulture);
        }

        private void CreateTour()
        {
            var tourDto = new TourDTO
            {
                Language = CultureInfo.GetCultureInfo(MostPopularLanguage.TwoLetterISOLanguageName),
                Location = MostPopularLocation,
                KeyPoints = new ObservableCollection<KeyPointDTO>(),
                StartTimes = new ObservableCollection<DateTime>(),
                ImagePaths = new ObservableCollection<string>(),
                Duration = new TimeSpan(1, 0, 0)
            };

            var form = new TourFormView(tourDto);
            bool? result = form.ShowDialog();

            if (result == true)
            {
            }
        }

        private void UpdateDetail()
        {
            if (SelectedRequest != null)
            {
                Location = $"{SelectedRequest.Location.City}, {SelectedRequest.Location.Country}";
                LanguageDetail = SelectedRequest.Language.TwoLetterISOLanguageName;
            }
            else
            {
                Location = string.Empty;
                LanguageDetail = string.Empty;
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string name) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

        public void ExecuteShortcut(Key key, ModifierKeys modifiers)
        {
            if (key == Key.N && modifiers == ModifierKeys.Control)
            {
                CreateTourCommand.Execute(null);
            }
            else if (key == Key.T && modifiers == ModifierKeys.Control)
            {
                ShowStatsCommand.Execute(null);
            }
        }
    }

    public class RequestStatsRow
    {
        public string Period { get; set; }
        public int Count { get; set; }
    }
}
