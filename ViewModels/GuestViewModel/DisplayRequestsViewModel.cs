using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.ObjectModel;
using BookingApp.DTO.GuestDTO;
using BookingApp.Service.GuestService;
using BookingApp.Repository;
using BookingApp.Repository.GuestRepository;
using BookingApp.Repository.OwnerRepository;
using BookingApp.Model;
using BookingApp.Model.OwnerModel;
using System.ComponentModel;
using BookingApp.View;

namespace BookingApp.ViewModels.GuestViewModel
{
    class DisplayRequestsViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<RequestReservationDTO> AllRequests { get; private set; }
        public ObservableCollection<RequestReservationDTO> PendingRequests { get; private set; }
        public ObservableCollection<RequestReservationDTO> ApprovedRequests { get; private set; }
        public ObservableCollection<RequestReservationDTO> RejectedRequests { get; private set; }

        private readonly RescheduleRequestRepository _rescheduleRequestRepository;
        private readonly AccommodationRepository _accommodationRepository;
        private readonly ImageRepository _imageRepository;
        private readonly ReservationService _reservationService;

        private readonly User _user;
        private readonly WebHostWindow _webHostWindow;

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

        public DisplayRequestsViewModel(User user, WebHostWindow hostWindow)
        {
            _user = user;
            _webHostWindow = hostWindow;

            AllRequests = new ObservableCollection<RequestReservationDTO>();
            PendingRequests = new ObservableCollection<RequestReservationDTO>();
            ApprovedRequests = new ObservableCollection<RequestReservationDTO>();
            RejectedRequests = new ObservableCollection<RequestReservationDTO>();

            _accommodationRepository = new AccommodationRepository();
            _rescheduleRequestRepository = new RescheduleRequestRepository();
            _imageRepository = new ImageRepository();
            _reservationService = new ReservationService();

            LoadRequests();
            ShowAll();
        }

        private void LoadRequests()
        {
            // Učitamo sve zahteve za korisnika
            var requests = _rescheduleRequestRepository.GetRequestByGuestId(_user.Id);

            AllRequests.Clear();
            PendingRequests.Clear();
            ApprovedRequests.Clear();
            RejectedRequests.Clear();

            var accommodations = _accommodationRepository.GetAll().ToDictionary(a => a.Id);
            var reservations = _reservationService.GetAll().ToDictionary(r => r.Id);

            foreach (var request in requests)
            {
                if (!accommodations.TryGetValue(request.AccommodationId, out var accommodation)) continue;
                if (!reservations.TryGetValue(request.ReservationId, out var reservation)) continue;

                accommodation.Images = _imageRepository.GetByAccommodationId(accommodation.Id);
                accommodation.CurrentImageIndex = 0;

                var dto = new RequestReservationDTO
                {
                    Id = request.RequestId,
                    GuestId = request.GuestId,
                    Accommodation = accommodation,
                    NewStartDate = request.NewStartDate,
                    NewEndDate = request.NewEndDate,
                    OldStartDate = request.OldStartDate,
                    OldEndDate = request.OldEndDate,
                    Reservation = reservation,
                    NumberOfGuests = reservation.NumberOfGuests,
                    NumberOfNights = (request.NewEndDate - request.NewStartDate).Days,
                    OwnerComment = request.OwnerComment,
                    Status = request.Status.ToString()
                };

                switch (request.Status)
                {
                    case RequestStatus.Pending:
                        PendingRequests.Add(dto);
                        break;
                    case RequestStatus.Approved:
                        ApprovedRequests.Add(dto);
                        break;
                    case RequestStatus.Rejected:
                        RejectedRequests.Add(dto);
                        break;
                }
            }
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
