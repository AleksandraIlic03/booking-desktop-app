using BookingApp.Model;
using BookingApp.Model.OwnerModel;
using BookingApp.ViewModel;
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
        public int Cleanliness { get; set; }
        public int OwnerBehavior { get; set; }
        public string Comment { get; set; }
        public List<Model.OwnerModel.Image> Images { get; set; } = new List<Model.OwnerModel.Image>();
        public DateTime ReviewDate { get; set; }

        public int OwnerId { get; set; }
        public int GuestId { get; set; }


        // DTO iz modela
        public static OwnerReviewDTO FromModel(OwnerReview review)
        {
            return new OwnerReviewDTO
            {
                Id = review.Id,
                ReservationId = review.ReservationId,
                Cleanliness = review.Cleanliness,
                OwnerBehavior = review.OwnerBehavior,
                Comment = review.Comment,
                Images = review.Images,
                ReviewDate = review.ReviewDate
            };
        }

        // Model iz DTO-a
        public static OwnerReview FromDTO(OwnerReviewDTO dto)
        {
            return new OwnerReview
            {
                Id = dto.Id,
                ReservationId = dto.ReservationId,
                Cleanliness = dto.Cleanliness,
                OwnerBehavior = dto.OwnerBehavior,
                Comment = dto.Comment,
                Images = dto.Images,
                ReviewDate = dto.ReviewDate
            };
        }


    }
}
