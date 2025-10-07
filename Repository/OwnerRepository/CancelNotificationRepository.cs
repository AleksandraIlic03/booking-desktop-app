using BookingApp.Model.OwnerModel;
using BookingApp.Serializer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.Repository.OwnerRepository
{
    public class CancelNotificationRepository
    {
        private const string FilePath = "../../../Resources/Data/cancel_notifications.csv";
        private readonly Serializer<CancelNotification> _serializer;
        private List<CancelNotification> _notifications;

        public CancelNotificationRepository()
        {
            _serializer = new Serializer<CancelNotification>();
            _notifications = _serializer.FromCSV(FilePath);
        }

        public void Add(CancelNotification notification)
        {
            notification.Id = NextId();
            _notifications.Add(notification);
            _serializer.ToCSV(FilePath, _notifications);
        }

        public IEnumerable<CancelNotification> GetByOwnerId(int ownerId)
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
