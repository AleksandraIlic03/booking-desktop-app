using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.DTO.GuestDTO
{
    // za pdf report
    internal class OwnerStatusDTO
    {
        public int OwnerId { get; set; }
        public double CleanlinessAvg { get; set; }
        public double RuleRespectAvg { get; set; }
        public int Count { get; set; }
    }
}
