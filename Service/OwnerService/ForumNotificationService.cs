using BookingApp.DTO.OwnerDTO;
using BookingApp.Model;
using BookingApp.Model.GuestModel;
using BookingApp.Model.OwnerModel;
using BookingApp.Repository.OwnerRepository;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BookingApp.Service.OwnerService
{
    public class ForumNotificationService
    {
        private readonly ForumNotificationRepository _repository = new ForumNotificationRepository();

       
        public event Action<int, string> OnNewForumForOwner;

        private readonly ForumNotificationRepository _notificationRepository = new ForumNotificationRepository();

      
        private readonly NotificationService _notificationService;

       
        public ForumNotificationService(NotificationService notificationService)
        {
            _notificationService = notificationService;
        }
        public void NotifyOwnersAboutNewForum(Forum forum)
        {
            var accommodationRepo = new AccommodationRepository();
            if (forum.Location == null) return;
            var owners = accommodationRepo.GetAll()
                .Where(a => a.Location != null && a.Location.Id == forum.Location.Id) 
                .Select(a => a.OwnerId)
                .Distinct()
                .ToList();

            string message = $"Otvoren je novi forum za lokaciju {forum.Location.City}, {forum.Location.Country}.";

            foreach (var ownerId in owners)
            {
               
                var notification = new ForumNotificationDTO
                {
                    OwnerId = ownerId,
                    Message = message,
                    CreatedAt = DateTime.Now,
                    IsRead = false
                };
                _repository.Add(notification.ToModel());
                OnNewForumForOwner?.Invoke(ownerId, message);
            }
        }
        public ForumNotification CreateNotification(int ownerId, string message)
        {
            var notification = new ForumNotification
            {
                OwnerId = ownerId,
                Message = message,
                CreatedAt = DateTime.Now,
                IsRead = false
            };

            _notificationRepository.Add(notification);
            return notification;
        }
        public IEnumerable<ForumNotificationDTO> GetNotificationsForOwner(int ownerId)
        {
            return _repository.GetByOwnerId(ownerId)
                              .Select(ForumNotificationDTO.FromModel);
        }
        public void MarkAsRead(int id)
        {
            _repository.MarkAsRead(id);
        }
    }
}