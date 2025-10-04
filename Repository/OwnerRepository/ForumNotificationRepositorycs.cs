using BookingApp.Model.OwnerModel;
using BookingApp.Serializer;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BookingApp.Repository.OwnerRepository
{
    public class ForumNotificationRepository
    {
        private const string FilePath = "../../../Resources/Data/forum_notifications.csv";
        private readonly Serializer<ForumNotification> _serializer;
        private List<ForumNotification> _notifications;

        public ForumNotificationRepository()
        {
            _serializer = new Serializer<ForumNotification>();
            _notifications = _serializer.FromCSV(FilePath);
        }

        public void Add(ForumNotification notification)
        {
            notification.Id = NextId();
            _notifications.Add(notification);
            _serializer.ToCSV(FilePath, _notifications);
        }

        public IEnumerable<ForumNotification> GetAll()
        {
            _notifications = _serializer.FromCSV(FilePath);
            return _notifications;
        }

        public IEnumerable<ForumNotification> GetByOwnerId(int ownerId)
        {
            _notifications = _serializer.FromCSV(FilePath);
            return _notifications.Where(n => n.OwnerId == ownerId);
        }

        public void MarkAsRead(int id)
        {
            _notifications = _serializer.FromCSV(FilePath);
            var notif = _notifications.FirstOrDefault(n => n.Id == id);
            if (notif != null)
            {
                notif.IsRead = true;
                _serializer.ToCSV(FilePath, _notifications);
            }
        }

        private int NextId()
        {
            if (_notifications.Count == 0) return 1;
            return _notifications.Max(n => n.Id) + 1;
        }
    }
}
