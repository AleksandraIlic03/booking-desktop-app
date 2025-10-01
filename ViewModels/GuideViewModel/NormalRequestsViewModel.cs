using BookingApp.DTO.GuideDTO;
using BookingApp.DTO.OwnerDTO;
using BookingApp.DTO.TouristDTO;
using BookingApp.Model;
using BookingApp.Model.GuideModel;
using BookingApp.Model.TouristModel;
using BookingApp.Repository.OwnerRepository;
using BookingApp.Repository.TouristRepository;
using BookingApp.Utill;
using BookingApp.View;
using BookingApp.View.GuideView.Tabs._4_Normal_Requests;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Data;
using System.Windows.Input;

namespace BookingApp.ViewModels.GuideViewModel
{
    public class NormalRequestsViewModel : INotifyPropertyChanged, IKeyboardShortcuts
    {
        public ObservableCollection<BookingApp.DTO.TouristDTO.TourRequestDTO> TourRequests { get; set; }

        private readonly TourRequestRepository _tourRequestRepository;
        private readonly TourReservationRepository _tourReservationRepository;
        private readonly TouristNotificationRepository _notificationRepository;

        private BookingApp.DTO.TouristDTO.TourRequestDTO _selectedRequest;
        public BookingApp.DTO.TouristDTO.TourRequestDTO SelectedRequest
        {
            get => _selectedRequest;
            set { _selectedRequest = value; OnPropertyChanged(nameof(SelectedRequest)); }
        }
        private ObservableCollection<BookingApp.DTO.TouristDTO.TourRequestDTO> _allRequests;
        public RelayCommand<object> AcceptCommand { get; set; }
        public RelayCommand<object> FilterCommand { get; set; }

        public event Action FocusListRequested;

        public NormalRequestsViewModel()
        {
            _tourRequestRepository = new TourRequestRepository();
            _tourReservationRepository = new TourReservationRepository();
            _notificationRepository = new TouristNotificationRepository();
            LoadTourRequests();

            AcceptCommand = new RelayCommand<object>(_ => AcceptRequest());
            FilterCommand = new RelayCommand<object>(_ => OpenFilterWindow());
        }

        private void LoadTourRequests()
        {
            var pendingRequests = _tourRequestRepository.GetByStatus(BookingApp.Model.TouristModel.TourRequestStatus.Pending);

            TourRequests = new ObservableCollection<BookingApp.DTO.TouristDTO.TourRequestDTO>(
                pendingRequests.Select(r => BookingApp.DTO.TouristDTO.TourRequestDTO.FromModel(r)).OrderByDescending(r => r.StartDateRange)
            );

            _allRequests = new ObservableCollection<BookingApp.DTO.TouristDTO.TourRequestDTO>(
                pendingRequests.Select(r => BookingApp.DTO.TouristDTO.TourRequestDTO.FromModel(r)).OrderByDescending(r => r.StartDateRange)
            );
        }

        private void AcceptRequest()
        {
            if (SelectedRequest == null) return;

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
                StartTimes = new ObservableCollection<DateTime>(),
                ImagePaths = new ObservableCollection<string>(),
                Duration = new TimeSpan(1, 0, 0),
                Capacity = SelectedRequest.Capacity,
                MinStartDate = SelectedRequest.StartDateRange,
                MaxStartDate = SelectedRequest.EndDateRange
            };

            var form = new TourFormView(tourDto);
            bool? result = form.ShowDialog();

            if (result == true)
            {
                var createdTour = form._vm.CreatedTour;

                SelectedRequest.Status = BookingApp.Model.TouristModel.TourRequestStatus.Accepted;
                _tourRequestRepository.Update(SelectedRequest.ToModel());

                var reservation = new Model.TourReservation(
                createdTour.Id, SelectedRequest.Tourists.Select(t => t.ToModel()).ToList(), createdTour.StartTimes[0], SelectedRequest.Tourists.Count);
                _tourReservationRepository.Save(reservation);

                var notification = new TouristNotification
                {
                    Title = "Tour request accepted!",
                    Message = $"Request for the tour {createdTour.Name} is accepted and tour is scheduled! Reservations are created automatically on {createdTour.StartTimes[0]}.",
                    Date = DateTime.Now
                };
                _notificationRepository.Save(notification);

                MessageBox.Show("Tour request accepted and tour created successfully!");
                LoadTourRequests();
                OnPropertyChanged(nameof(TourRequests));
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

                TourRequests = new ObservableCollection<BookingApp.DTO.TouristDTO.TourRequestDTO>(filtered);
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
