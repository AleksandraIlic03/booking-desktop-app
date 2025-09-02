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
        public int Id { get; set; }
        public int OwnerId { get; set; }
        public int ReservationId { get; set; }
        public string Message { get; set; }
        public DateTime SentDate { get; set; }
        public bool IsRead { get; set; }

        public static NotificationDTO FromModel(Notification notification) => new NotificationDTO
        {
            Id = notification.Id,
            OwnerId = notification.OwnerId,
            ReservationId = notification.ReservationId,
            Message = notification.Message,
            SentDate = notification.SentDate,
            IsRead = notification.IsRead
        };

        public Notification ToModel() => new Notification
        {
            Id = this.Id,
            OwnerId = this.OwnerId,
            ReservationId = this.ReservationId,
            Message = this.Message,
            SentDate = this.SentDate,
            IsRead = this.IsRead
        };
    }
}