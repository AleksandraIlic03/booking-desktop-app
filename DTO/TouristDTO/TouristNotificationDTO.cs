using BookingApp.Model.TouristModel;
using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace BookingApp.DTO.TouristDTO
{
    public class TouristNotificationDTO : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        private int _id;
        private string _title;
        private string _message;
        private DateTime _date;

        public int Id
        {
            get => _id;
            set { _id = value; OnPropertyChanged(); }
        }

        public string Title
        {
            get => _title;
            set { _title = value; OnPropertyChanged(); }
        }

        public string Message
        {
            get => _message;
            set { _message = value; OnPropertyChanged(); }
        }

        public DateTime Date
        {
            get => _date;
            set { _date = value; OnPropertyChanged(); }
        }

        public TouristNotificationDTO() { }

        public TouristNotificationDTO(TouristNotification notification)
        {
            Id = notification.Id;
            Title = notification.Title;
            Message = notification.Message;
            Date = notification.Date;
        }

        public TouristNotification ToModel()
        {
            return new TouristNotification(
                Id,
                Title,
                Message,
                Date
            );
        }

        private void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
