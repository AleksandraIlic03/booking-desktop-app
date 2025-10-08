using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.Model.OwnerModel
{
    public class LocationSuggestion
    {
        public string LocationName { get; set; }
        public int NumberOfReservations { get; set; }
        public double OccupancyPercentage { get; set; } 
        public bool SuggestOpen { get; set; }
    }
}
