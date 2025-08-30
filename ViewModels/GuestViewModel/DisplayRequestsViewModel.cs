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

namespace BookingApp.ViewModels.GuestViewModel
{
    class DisplayRequestsViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<RequestReservationDTO> AllRequests { get; private set; } = new();
        public ObservableCollection<RequestReservationDTO> PendingRequests { get; private set; } = new();
        public ObservableCollection<RequestReservationDTO> ApprovedRequests { get; private set; } = new();
        public ObservableCollection<RequestReservationDTO> RejectedRequests { get; private set; } = new();

        private readonly RescheduleRequestRepository _rescheduleRequestRepository = new RescheduleRequestRepository();
        private readonly AccommodationService _accommodationService = new AccommodationService();
        private readonly ReservationService _reservationService = new ReservationService();

        private readonly User _user;
        private readonly WebHostWindow _webHostWindow;

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

        public DisplayRequestsViewModel(User user, WebHostWindow hostWindow)
        {
            _user = user;
            _webHostWindow = hostWindow;

            LoadRequests();
            ShowAll();
        }

        private void LoadRequests()
        {
            var requests = _rescheduleRequestRepository.GetRequestByGuestId(_user.Id);
            ClearRequests();

            var accommodations = _accommodationService.GetAll().ToDictionary(a => a.Id);
            var reservations = _reservationService.GetAll().ToDictionary(r => r.Id);

            var statusMap = new Dictionary<RequestStatus, ObservableCollection<RequestReservationDTO>>
            {
                { RequestStatus.Pending, PendingRequests },
                { RequestStatus.Approved, ApprovedRequests },
                { RequestStatus.Rejected, RejectedRequests }
            };

            foreach (var request in requests)
            {
                if (!accommodations.TryGetValue(request.AccommodationId, out var accommodation)) continue;
                if (!reservations.TryGetValue(request.ReservationId, out var reservation)) continue;
                accommodation = _accommodationService.LoadImages(accommodation);

                if (statusMap.TryGetValue(request.Status, out var list))
                {
                    list.Add(RequestReservationDTO.From(request, accommodation, reservation));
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
        private void ShowRequests(IEnumerable<RequestReservationDTO> requests)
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
