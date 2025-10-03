using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using BookingApp.DTO.GuideDTO;
using BookingApp.DTO.OwnerDTO;
using BookingApp.DTO.TouristDTO;
using BookingApp.Repository.TouristRepository;
using BookingApp.Service.GuideService;
using BookingApp.Utill;
using BookingApp.View;
using BookingApp.View.GuideView.Tabs._4_Normal_Requests;

namespace BookingApp.ViewModels.GuideViewModel
{
    public class ComplexRequestPartViewModel : INotifyPropertyChanged, IKeyboardShortcuts
    {
        public ObservableCollection<ComplexRequestPartDTO> RequestParts { get; set; }

        private readonly ComplexRequestPartRepository _partRepository;

        private ComplexRequestPartDTO _selectedPart;
        public ComplexRequestPartDTO SelectedPart
        {
            get => _selectedPart;
            set
            {
                _selectedPart = value;
                OnPropertyChanged(nameof(SelectedPart));
            }
        }
        private ObservableCollection<ComplexRequestPartDTO> _allRequests;
        public RelayCommand<object> AcceptCommand { get; set; }
        public RelayCommand<object> FilterCommand { get; set; }

        public event Action FocusListRequested;

        public ComplexRequestPartViewModel(ObservableCollection<ComplexRequestPartDTO> subRequests)
        {
            _partRepository = new ComplexRequestPartRepository();
            RequestParts = new ObservableCollection<ComplexRequestPartDTO>(subRequests);
            _allRequests = new ObservableCollection<ComplexRequestPartDTO>(RequestParts);

            AcceptCommand = new RelayCommand<object>(_ => AcceptRequest());
            FilterCommand = new RelayCommand<object>(_ => OpenFilterWindow());
        }

        private void AcceptRequest()
        {
            if (
                SelectedPart == null
                || SelectedPart.Status == Model.TouristModel.TourRequestStatus.Accepted
            )
                return;

            if (RequestParts.Any(r => r.GuideId == GuideSession.LoggedInUser.Id))
            {
                MessageBox.Show(
                    "Možete prihvatiti samo jedan deo kompleksnog zahteva.",
                    "Ograničenje",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning
                );
                return;
            }

            var possibleDatesWindow = new PossibleDatesView(
                SelectedPart.StartDateRange ?? DateTime.Now,
                SelectedPart.EndDateRange ?? DateTime.Now,
                RequestParts.ToList()
            );
            bool? result = possibleDatesWindow.ShowDialog();

            if (result != true || !possibleDatesWindow.VM.SelectedStartTime.HasValue)
                return;

            var selectedDate = possibleDatesWindow.VM.SelectedStartTime.Value;
            var duration =
                TimeSpan.FromHours(possibleDatesWindow.VM.DurationHours)
                + TimeSpan.FromMinutes(possibleDatesWindow.VM.DurationMinutes);

            var tourDto = new TourDTO
            {
                Description = SelectedPart.Description,
                Language = CultureInfo.GetCultureInfo(
                    SelectedPart.Language.TwoLetterISOLanguageName
                ),
                Location = new LocationDTO
                {
                    City = SelectedPart.Location.City,
                    Country = SelectedPart.Location.Country,
                },
                KeyPoints = new ObservableCollection<KeyPointDTO>(),
                StartTimes = new ObservableCollection<DateTime> { selectedDate },
                ImagePaths = new ObservableCollection<string>(),
                Duration = duration,
            };

            var form = new TourFormView(tourDto, false);
            bool? tourResult = form.ShowDialog();

            if (tourResult == true)
            {
                SelectedPart.Status = Model.TouristModel.TourRequestStatus.Accepted;
                SelectedPart.StartTime = selectedDate;
                SelectedPart.Duration = duration;
                SelectedPart.GuideId = GuideSession.LoggedInUser.Id;
                _partRepository.Update(SelectedPart.ToModel());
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
                    (
                        string.IsNullOrWhiteSpace(filter.City)
                            && string.IsNullOrWhiteSpace(filter.Country)
                        || (
                            !string.IsNullOrWhiteSpace(filter.City)
                            && !string.IsNullOrWhiteSpace(filter.Country)
                            && t.Location.City.Equals(
                                filter.City,
                                StringComparison.OrdinalIgnoreCase
                            )
                            && t.Location.Country.Equals(
                                filter.Country,
                                StringComparison.OrdinalIgnoreCase
                            )
                        )
                    )
                    && (
                        filter.Language == null
                        || t.Language.TwoLetterISOLanguageName
                            == filter.Language.TwoLetterISOLanguageName
                    )
                    && (!filter.Capacity.HasValue || t.Capacity <= filter.Capacity)
                    && (!filter.StartDate.HasValue || t.StartDateRange >= filter.StartDate.Value)
                    && (!filter.EndDate.HasValue || t.EndDateRange <= filter.EndDate.Value)
                );

                RequestParts = new ObservableCollection<ComplexRequestPartDTO>(filtered);
                OnPropertyChanged(nameof(RequestParts));
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(string propertyName) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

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
