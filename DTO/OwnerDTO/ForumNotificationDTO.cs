using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.DTO.OwnerDTO
{
    public class ForumNotificationDTO
    {
        public int Id { get; set; }
        public int OwnerId { get; set; }
        public string Message { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsRead { get; set; }

      
        public static ForumNotificationDTO FromModel(BookingApp.Model.OwnerModel.ForumNotification notification)
        {
            return new ForumNotificationDTO
            {
                Id = notification.Id,
                OwnerId = notification.OwnerId,
                Message = notification.Message,
                CreatedAt = notification.CreatedAt,
                IsRead = notification.IsRead
            };
        }

        public BookingApp.Model.OwnerModel.ForumNotification ToModel()
        {
            return new BookingApp.Model.OwnerModel.ForumNotification
            {
                Id = this.Id,
                OwnerId = this.OwnerId,
                Message = this.Message,
                CreatedAt = this.CreatedAt,
                IsRead = this.IsRead
            };
        }
    }
}
