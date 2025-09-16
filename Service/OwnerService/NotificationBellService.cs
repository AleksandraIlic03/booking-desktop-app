using BookingApp.Model.OwnerModel;
using BookingApp.Repository.GuestRepository;
using BookingApp.Repository.OwnerRepository;
using System;
using System.Linq;

namespace BookingApp.Service.OwnerService
{
    public class NotificationBellService
    {
        private readonly int _ownerId;
        private readonly ReservationRepository _reservationRepository;
        private readonly RescheduleRequestRepository _requestRepository;
        // Kasnije: SystemSuggestionRepository, ForumRepository

        public NotificationBellService(int ownerId)
        {
            _ownerId = ownerId;
            _reservationRepository = new ReservationRepository();
            _requestRepository = new RescheduleRequestRepository();
        }

        // Broj neocenjenih gostiju
        public int UnratedGuests => _reservationRepository
            .GetPendingReviewsByOwner(_ownerId)
            .Count(r => (DateTime.Now - r.EndDate).TotalDays is >= 0 and <= 5);

        // Broj pending zahteva za pomeranje
        public int PendingReschedules => _requestRepository
            .GetByOwnerId(_ownerId)
            .Count(r => r.Status == RequestStatus.Pending);

        // Placeholder za sist. sugestije i forume
        public int SystemSuggestions => 2;
        public int NewForums => 1;

        // Ukupno
        public int TotalNotifications => UnratedGuests + PendingReschedules + SystemSuggestions + NewForums;

        // Event za sve view-ove
        public event Action<int> OnTotalCountChanged;

        // Poziva se kada treba osvežiti badge
        public void Refresh()
        {
            OnTotalCountChanged?.Invoke(TotalNotifications);
        }

        // Ovde možeš dodati i metode za toast poruke
    }
}
