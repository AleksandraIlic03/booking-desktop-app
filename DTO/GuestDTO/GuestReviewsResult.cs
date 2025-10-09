using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.DTO.GuestDTO
{
    public class GuestReviewsResult
    {
        public ObservableCollection<GuestReviewDTO> PendingReviews { get; set; } = new();
        public ObservableCollection<GuestReviewDTO> CompletedReviews { get; set; } = new();
    }
}
