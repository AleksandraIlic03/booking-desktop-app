using BookingApp.Model.OwnerModel;
using System;

namespace BookingApp.DTO.OwnerDTO
{
    public class CancelNotificationDTO
    {
        public int Id { get; set; }
        public int OwnerId { get; set; }
        public int ReservationId { get; set; }
        public string Message { get; set; }
        public DateTime SentDate { get; set; }
        public bool IsRead { get; set; }

        public static CancelNotificationDTO FromModel(CancelNotification notification) => new CancelNotificationDTO
        {
            Id = notification.Id,
            OwnerId = notification.OwnerId,
            ReservationId = notification.ReservationId,
            Message = notification.Message,
            SentDate = notification.SentDate,
            IsRead = notification.IsRead
        };

        public BookingApp.Model.OwnerModel.CancelNotification ToModel()
        {
            return new BookingApp.Model.OwnerModel.CancelNotification
            {
                Id = this.Id,
                ReservationId = this.ReservationId,
                OwnerId = this.OwnerId,
                Message = this.Message,
                SentDate = this.SentDate,
                IsRead = this.IsRead
            };
        }
    }
}