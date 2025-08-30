using System.Collections.Generic;
using System.Linq;
using System.Collections.ObjectModel;
using BookingApp.DTO.GuestDTO;
using BookingApp.Service.GuestService;
using BookingApp.Repository.OwnerRepository;
using BookingApp.Model;
using BookingApp.Model.OwnerModel;
using System.ComponentModel;
using BookingApp.View;
using BookingApp.Service.OwnerService;
using BookingApp.Model.GuestModel;

namespace BookingApp.ViewModels.GuestViewModel
{
    class DisplayRequestsViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<RescheduleRequestDTO> AllRequests { get; private set; } = new();
        public ObservableCollection<RescheduleRequestDTO> PendingRequests { get; private set; } = new();
        public ObservableCollection<RescheduleRequestDTO> ApprovedRequests { get; private set; } = new();
        public ObservableCollection<RescheduleRequestDTO> RejectedRequests { get; private set; } = new();

        private readonly RescheduleRequestRepository _rescheduleRequestRepository = new RescheduleRequestRepository();
        private readonly AccommodationService _accommodationService = new AccommodationService();
        private readonly ReservationService _reservationService = new ReservationService();

        private readonly User _user;

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

        public DisplayRequestsViewModel(User user)
        {
            _user = user;

            LoadRequests();
            ShowAll();
        }
        private Dictionary<RequestStatus, ObservableCollection<RescheduleRequestDTO>> StatusMap =>
            new Dictionary<RequestStatus, ObservableCollection<RescheduleRequestDTO>>
            {
                { RequestStatus.Pending, PendingRequests },
                { RequestStatus.Approved, ApprovedRequests },
                { RequestStatus.Rejected, RejectedRequests }
            };
        private RescheduleRequestDTO MapToDto(RescheduleRequest request, Accommodation accommodation, Reservation reservation)
        {
            var loadedAccommodation = _accommodationService.LoadImages(accommodation);
            return RescheduleRequestDTO.From(request, loadedAccommodation, reservation);
        }
        private void LoadRequests()
        {
            ClearRequests();

            var requests = _rescheduleRequestRepository.GetRequestByGuestId(_user.Id);
            var accommodations = _accommodationService.GetAll().ToDictionary(a => a.Id);
            var reservations = _reservationService.GetAll().ToDictionary(r => r.Id);

            foreach (var request in requests)
            {
                if (!accommodations.TryGetValue(request.AccommodationId, out var accommodation)) continue;
                if (!reservations.TryGetValue(request.ReservationId, out var reservation)) continue;

                if (StatusMap.TryGetValue(request.Status, out var list))
                {
                    list.Add(MapToDto(request, accommodation, reservation));
                }
            }
        }
        private void ClearRequests()
        {
            AllRequests.Clear();
            PendingRequests.Clear();
            ApprovedRequests.Clear();
            RejectedRequests.Clear();
        }
        // Metoda za filtriranje kolekcija
        private void ShowRequests(IEnumerable<RescheduleRequestDTO> requests)
        {
            AllRequests.Clear();
            foreach (var r in requests.OrderByDescending(r => r.Id))
                AllRequests.Add(r);
            OnPropertyChanged(nameof(AllRequests));
        }
        public void ShowAll() => ShowRequests(PendingRequests.Concat(ApprovedRequests).Concat(RejectedRequests));
        public void ShowApproved() => ShowRequests(ApprovedRequests);
        public void ShowPending() => ShowRequests(PendingRequests);
        public void ShowRejected() => ShowRequests(RejectedRequests);
    }
}
