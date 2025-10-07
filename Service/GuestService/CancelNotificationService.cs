using BookingApp.DTO.OwnerDTO;
using BookingApp.Model;
using BookingApp.Model.GuestModel;
using BookingApp.Model.OwnerModel;
using BookingApp.Repository.GuestRepository;
using BookingApp.Repository.OwnerRepository;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BookingApp.Service.OwnerService
{
    public class CancelNotificationService
    {
        private readonly CancelNotificationRepository _repository = new CancelNotificationRepository();

        public event Action<int, string> OnCancelReservationForOwner;


        private readonly NotificationService _notificationService;

       
        public CancelNotificationService(NotificationService notificationService)
        {
            _notificationService = notificationService;
        }
        public void NotifyOwnersAboutCancelReservation(Reservation reservation)
        {
            var accommodationRepo = new AccommodationRepository();

            if (reservation == null || !reservation.IsCancel) return;
            var accommodation = accommodationRepo.GetById(reservation.AccommodationId);
            if (accommodation == null) return;

            int ownerId = accommodation.OwnerId;
            string message = $"Otkazana je rezervacija za smeštaj {accommodation.Name} u periodu {reservation.StartDate:dd.MM.yyyy.} - {reservation.EndDate:dd.MM.yyyy.}.";

            var notification = new CancelNotificationDTO
                {
                    OwnerId = ownerId,
                    ReservationId = reservation.Id,
                    Message = message,
                    SentDate = DateTime.Now,
                    IsRead = false
                };
                _repository.Add(notification.ToModel());
                OnCancelReservationForOwner?.Invoke(ownerId, message);
        }
      
        public IEnumerable<CancelNotificationDTO> GetNotificationsForOwner(int ownerId)
        {
            return _repository.GetByOwnerId(ownerId)
                              .Select(CancelNotificationDTO.FromModel);
        }
        public void MarkAsRead(int id)
        {
            _repository.MarkAsRead(id);
        }
    }
}