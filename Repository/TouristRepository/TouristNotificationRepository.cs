using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookingApp.Model.TouristModel;
using BookingApp.Serializer;

namespace BookingApp.Repository.TouristRepository
{
    public class TouristNotificationRepository
    {
        private const string FilePath = "../../../Resources/Data/tourist_notifications.csv";

        private readonly Serializer<TouristNotification> _serializer;

        private List<TouristNotification> _notifications;

        public TouristNotificationRepository()
        {
            _serializer = new Serializer<TouristNotification>();
            _notifications = _serializer.FromCSV(FilePath);
        }

        public List<TouristNotification> GetAll()
        {
            return _serializer.FromCSV(FilePath);
        }

        public TouristNotification Save(TouristNotification notification)
        {
            notification.Id = NextId();
            _notifications = _serializer.FromCSV(FilePath);
            _notifications.Add(notification);
            _serializer.ToCSV(FilePath, _notifications);
            return notification;
        }

        public int NextId()
        {
            _notifications = _serializer.FromCSV(FilePath);
            if (_notifications.Count < 1)
            {
                return 1;
            }
            return _notifications.Max(c => c.Id) + 1;
        }
    }
}
