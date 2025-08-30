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


        private int NextId()
        {
            _notifications = _serializer.FromCSV(FilePath);
            if (_notifications.Count == 0)
                return 1;
            return _notifications.Max(n => n.Id) + 1;
        }
    }
}
