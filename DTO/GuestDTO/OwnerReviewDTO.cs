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


        public OwnerReviewDTO ToDTO()
        {
            return new OwnerReviewDTO
            {
                Id = this.Id,
                ReservationId = this.ReservationId,
                Cleanliness = this.Cleanliness,
                OwnerBehavior = this.OwnerBehavior,
                Comment = this.Comment,
                Images = this.Images,
                ReviewDate = this.ReviewDate
            };
        }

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
