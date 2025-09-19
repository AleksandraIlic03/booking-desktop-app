using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.DTO.OwnerDTO
{
    public class AccommodationAverageRatingReportItemDTO
    {
        public string AccommodationName { get; set; }
        public string Location { get; set; }
        public string Type { get; set; }

        public double AvgCleanliness { get; set; }
        public double AvgOwnerBehavior { get; set; }

        public int RatingsCount { get; set; }
    }
}
