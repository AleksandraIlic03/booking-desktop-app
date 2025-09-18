using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.ViewModels.TouristViewModel
{
    public class TourRatingDisplay
    {
        public int ExecutionId { get; set; }
        public string Name { get; set; }
        public string Location { get; set; }
        public DateTime StartTime { get; set; }
        public double Rating { get; set; }
        public TourRatingDisplay() {
            ExecutionId = -1;
            Name = string.Empty;
            Location = string.Empty;
            StartTime = DateTime.MinValue;
            Rating = 0;
        }
    }
}
