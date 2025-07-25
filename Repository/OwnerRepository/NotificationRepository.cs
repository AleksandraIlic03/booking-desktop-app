using BookingApp.Model.OwnerModel;
using BookingApp.Serializer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.Repository.OwnerRepository
{
    internal class NotificationRepository
    {
        private const string FilePath = "../../../Resources/Data/notifications.csv";

        private readonly Serializer<Notification> _serializer;
        private List<Notification> _notifications;

        public NotificationRepository()
        {
            _serializer = new Serializer<Notification>();
            _notifications = _serializer.FromCSV(FilePath);
        }

        public List<Notification> GetAll()
        {
            return _serializer.FromCSV(FilePath);
        }

        public Notification Save(Notification notification)
        {
            notification.Id = NextId();
            _notifications = _serializer.FromCSV(FilePath);
            _notifications.Add(notification);
            _serializer.ToCSV(FilePath, _notifications);
            return notification;
        }

        public Notification Update(Notification notification)
        {
            _notifications = _serializer.FromCSV(FilePath);
            Notification current = _notifications.Find(n => n.Id == notification.Id);
            int index = _notifications.IndexOf(current);
            if (index >= 0)
            {
                _notifications.RemoveAt(index);
                _notifications.Insert(index, notification);
                _serializer.ToCSV(FilePath, _notifications);
            }
            return notification;
        }

        public void Delete(Notification notification)
        {
            _notifications = _serializer.FromCSV(FilePath);
            Notification found = _notifications.Find(n => n.Id == notification.Id);
            if (found != null)
            {
                _notifications.Remove(found);
                _serializer.ToCSV(FilePath, _notifications);
            }
        }

        public Notification GetById(int id)
        {
            _notifications = _serializer.FromCSV(FilePath);
            return _notifications.FirstOrDefault(n => n.Id == id);
        }

        public List<Notification> GetByReceiverId(int receiverId)
        {
            return GetAll().Where(n => n.ReceiverId == receiverId).ToList();
        }

        public List<Notification> GetUnreadByReceiverId(int receiverId)
        {
            return GetAll().Where(n => n.ReceiverId == receiverId && !n.IsRead).ToList();
        }

        private int NextId()
        {
            _notifications = _serializer.FromCSV(FilePath);
            if (_notifications.Count == 0)
                return 1;
            return _notifications.Max(n => n.Id) + 1;
        }
    }
}
