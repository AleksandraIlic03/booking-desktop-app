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
    

        public NotificationBellService(int ownerId)
        {
            _ownerId = ownerId;
            _reservationRepository = new ReservationRepository();
            _requestRepository = new RescheduleRequestRepository();
        }

       
        public int UnratedGuests => _reservationRepository
            .GetPendingReviewsByOwner(_ownerId)
            .Count(r => (DateTime.Now - r.EndDate).TotalDays is >= 0 and <= 5);

       
        public int PendingReschedules => _requestRepository
            .GetByOwnerId(_ownerId)
            .Count(r => r.Status == RequestStatus.Pending);

     
        public int SystemSuggestions => 2;
        public int NewForums => 1;

       
        public int TotalNotifications => UnratedGuests + PendingReschedules + SystemSuggestions + NewForums;

      
        public event Action<int> OnTotalCountChanged;

      
        public void Refresh()
        {
            OnTotalCountChanged?.Invoke(TotalNotifications);
        }

      
    }
}
