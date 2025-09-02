using BookingApp.Model.OwnerModel;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.DTO.OwnerDTO
{
    public class NotificationDTO
    {
        private int _id;
        public int Id
        {
            get => _id;
            set { _id = value; OnPropertyChanged(nameof(Id)); }
        }

        private int _ownerId;
        public int OwnerId
        {
            get => _ownerId;
            set { _ownerId = value; OnPropertyChanged(nameof(OwnerId)); }
        }

        private int _reservationId;
        public int ReservationId
        {
            get => _reservationId;
            set { _reservationId = value; OnPropertyChanged(nameof(ReservationId)); }
        }

        private string _message;
        public string Message
        {
            get => _message;
            set { _message = value; OnPropertyChanged(nameof(Message)); }
        }

        private DateTime _sentDate;
        public DateTime SentDate
        {
            get => _sentDate;
            set { _sentDate = value; OnPropertyChanged(nameof(SentDate)); }
        }

        private bool _isRead;
        public bool IsRead
        {
            get => _isRead;
            set { _isRead = value; OnPropertyChanged(nameof(IsRead)); }
        }

        // Konverzija iz modela u DTO
        public static NotificationDTO FromModel(Notification notification)
        {
            return new NotificationDTO
            {
                Id = notification.Id,
                OwnerId = notification.OwnerId,
                ReservationId = notification.ReservationId,
                Message = notification.Message,
                SentDate = notification.SentDate,
                IsRead = notification.IsRead
            };
        }

        // Konverzija iz DTO u model
        public Notification ToModel()
        {
            return new Notification
            {
                Id = this.Id,
                OwnerId = this.OwnerId,
                ReservationId = this.ReservationId,
                Message = this.Message,
                SentDate = this.SentDate,
                IsRead = this.IsRead
            };
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}