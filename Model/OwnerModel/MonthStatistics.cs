using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.Model.OwnerModel
{
    public class MonthStatistics
    {
        public string Month { get; set; }
        public int Reservations { get; set; }
        public int Cancellations { get; set; }
        public int Reschedulings { get; set; }
        public double OccupancyRate { get; set; } 
    }
}
