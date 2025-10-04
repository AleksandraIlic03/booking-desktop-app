using BookingApp.Model.OwnerModel;
using BookingApp.Serializer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.Repository.OwnerRepository
{
    public class NotificationRepository
    {
        private const string FilePath = "../../../Resources/Data/notifications.csv";
        private readonly Serializer<Notification> _serializer;
        private List<Notification> _notifications;

        public NotificationRepository()
        {
            _serializer = new Serializer<Notification>();
            _notifications = _serializer.FromCSV(FilePath);
        }

        public List<Notification> GetAll() => _notifications;

        public Notification Save(Notification notification)
        {
            notification.Id = _notifications.Count > 0 ? _notifications.Max(n => n.Id) + 1 : 1;
            _notifications.Add(notification);
            _serializer.ToCSV(FilePath, _notifications);
            return notification;
        }

        public void MarkAsRead(int id)
        {
            var notif = _notifications.FirstOrDefault(n => n.Id == id);
            if (notif != null)
            {
                notif.IsRead = true;
                _serializer.ToCSV(FilePath, _notifications);
            }
        }

        public List<Notification> GetByOwner(int ownerId)
        {
            return _notifications.Where(n => n.OwnerId == ownerId).ToList();
        }
    }
}
