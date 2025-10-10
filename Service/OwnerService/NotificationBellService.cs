using BookingApp.Model.OwnerModel;
using BookingApp.Repository.GuestRepository;
using BookingApp.Repository.OwnerRepository;
using System;
using System.Linq;
using BookingApp.ViewModels;
namespace BookingApp.Service.OwnerService
{
    public class NotificationBellService
    {
        private readonly int _ownerId;
        private readonly ReservationRepository _reservationRepository;
        private readonly RescheduleRequestRepository _requestRepository;
        private readonly ForumRepository _forumRepository;
        private readonly SuggestionsWindowViewModel _suggestionsViewModel;

        public NotificationBellService(int ownerId)
        {
            _ownerId = ownerId;
            _reservationRepository = new ReservationRepository();
            _requestRepository = new RescheduleRequestRepository();
            _forumRepository = new ForumRepository();
            _suggestionsViewModel = new SuggestionsWindowViewModel(ownerId);
        }

       
        public int UnratedGuests => _reservationRepository
            .GetPendingReviewsByOwner(_ownerId)
            .Count(r => (DateTime.Now - r.EndDate).TotalDays is >= 0 and <= 5);

       
        public int PendingReschedules => _requestRepository
            .GetByOwnerId(_ownerId)
            .Count(r => r.Status == RequestStatus.Pending);

        public int AllForums => _forumRepository.GetAll().Count;

        public int SystemSuggestions =>_suggestionsViewModel.OpenSuggestions.Count + _suggestionsViewModel.CloseSuggestions.Count;


        public int TotalNotifications => UnratedGuests + PendingReschedules + SystemSuggestions + AllForums;

      
        public event Action<int> OnTotalCountChanged;

      
        public void Refresh()
        {
            OnTotalCountChanged?.Invoke(TotalNotifications);
        }

      
    }
}
