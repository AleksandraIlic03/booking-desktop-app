using BookingApp.DTO.GuideDTO;
using BookingApp.DTO.OwnerDTO;
using BookingApp.Utill;
using BookingApp.View;
using BookingApp.View.GuideView.Tabs._4_Normal_Requests;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace BookingApp.ViewModels.GuideViewModel
{
    public class ComplexRequestPartViewModel : INotifyPropertyChanged, IKeyboardShortcuts
    {
        public ObservableCollection<TourRequestDTO> TourRequests { get; set; }

        private TourRequestDTO _selectedRequest;
        public TourRequestDTO SelectedRequest
        {
            get => _selectedRequest;
            set { _selectedRequest = value; OnPropertyChanged(nameof(SelectedRequest)); }
        }
        private ObservableCollection<TourRequestDTO> _allRequests;
        public RelayCommand<object> AcceptCommand { get; set; }
        public RelayCommand<object> FilterCommand { get; set; }

        public event Action FocusListRequested;

        public ComplexRequestPartViewModel(ObservableCollection<TourRequestDTO> subRequests)
        {
            TourRequests = new ObservableCollection<TourRequestDTO>(subRequests);
            _allRequests = new ObservableCollection<TourRequestDTO>(TourRequests);

            AcceptCommand = new RelayCommand<object>(_ => AcceptRequest());
            FilterCommand = new RelayCommand<object>(_ => OpenFilterWindow());
        }

        private void AcceptRequest()
        {
            if (SelectedRequest == null || SelectedRequest.Status == TourRequestStatus.Accepted) return;

            var possibleDatesWindow = new PossibleDatesView(SelectedRequest.StartDateRange ?? DateTime.Now,
                                                    SelectedRequest.EndDateRange ?? DateTime.Now);
            bool? result = possibleDatesWindow.ShowDialog();

            if (result != true || !possibleDatesWindow.VM.SelectedStartTime.HasValue) return;

            var selectedDate = possibleDatesWindow.VM.SelectedStartTime.Value;

            var tourDto = new TourDTO
            {
                Description = SelectedRequest.Description,
                Language = CultureInfo.GetCultureInfo(SelectedRequest.Language.TwoLetterISOLanguageName),
                Location = new LocationDTO
                {
                    City = SelectedRequest.Location.City,
                    Country = SelectedRequest.Location.Country
                },
                KeyPoints = new ObservableCollection<KeyPointDTO>(),
                StartTimes = new ObservableCollection<DateTime> { selectedDate },
                ImagePaths = new ObservableCollection<string>(),
                Duration = new TimeSpan(1, 0, 0)
            };

            var form = new TourFormView(tourDto);
            bool? tourResult = form.ShowDialog();

            if (tourResult == true)
            {
                SelectedRequest.Status = TourRequestStatus.Accepted;
            }
        }

        private void OpenFilterWindow()
        {
            var filterWindow = new FilterRequestsView();
            bool? result = filterWindow.ShowDialog();

            if (result == true)
            {
                var filter = filterWindow.VM;

                var filtered = _allRequests.Where(t =>
                    (string.IsNullOrWhiteSpace(filter.City) && string.IsNullOrWhiteSpace(filter.Country) ||
                     (!string.IsNullOrWhiteSpace(filter.City) && !string.IsNullOrWhiteSpace(filter.Country) &&
                      t.Location.City.Equals(filter.City, StringComparison.OrdinalIgnoreCase) &&
                      t.Location.Country.Equals(filter.Country, StringComparison.OrdinalIgnoreCase))) &&
                    (filter.Language == null || t.Language.TwoLetterISOLanguageName == filter.Language.TwoLetterISOLanguageName) &&
                    (!filter.Capacity.HasValue || t.Capacity <= filter.Capacity) &&
                    (!filter.StartDate.HasValue || t.StartDateRange >= filter.StartDate.Value) &&
                    (!filter.EndDate.HasValue || t.EndDateRange <= filter.EndDate.Value)
                );

                TourRequests = new ObservableCollection<TourRequestDTO>(filtered);
                OnPropertyChanged(nameof(TourRequests));
            }
        }


        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

        public void FocusListAndSelectFirst()
        {
            FocusListRequested?.Invoke();
        }

        public void ExecuteShortcut(Key key, ModifierKeys modifiers)
        {
            if (key == Key.I && modifiers == ModifierKeys.Control)
            {
                FocusListAndSelectFirst();
            }
            else if (key == Key.F && modifiers == ModifierKeys.Control)
            {
                OpenFilterWindow();
            }
            else if (key == Key.Enter && modifiers == ModifierKeys.Control)
            {
                AcceptRequest();
            }
        }
    }
}
