using BookingApp.Model;
using BookingApp.Model.OwnerModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace BookingApp.DTO.GuestDTO
{
    public class OwnerReviewDTO
    {
        public int Id { get; set; }
        public int ReservationId { get; set; }
        public int CleanlinessRating { get; set; }
        public int HostBehaviorRating { get; set; }
        public int AccommodationId { get; set; }
        public string Comment { get; set; }
        public List<Model.OwnerModel.Image> Images { get; set; } = new List<Model.OwnerModel.Image>();
        public DateTime ReviewDate { get; set; }

        public int OwnerId { get; set; }
        public int GuestId { get; set; }
        public OwnerReview ToEntity()
        {
            return new OwnerReview
            {
                ReservationId = this.ReservationId,
                AccommodationId = this.AccommodationId,
                Cleanliness = this.CleanlinessRating,
                OwnerBehavior = this.HostBehaviorRating,
                Comment = this.Comment,
                Images = this.Images,
                ReviewDate = DateTime.Now,
                GuestId = this.GuestId,
                OwnerId = this.OwnerId
            };
        }

    }
}
