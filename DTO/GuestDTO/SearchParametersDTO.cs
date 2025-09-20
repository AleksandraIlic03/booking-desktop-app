using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.DTO.GuestDTO
{
    public class SearchParametersDTO
    {
        public string Name { get; set; }
        public string City { get; set; }
        public string Country { get; set; }
        public string Type { get; set; }
        public int Guests { get; set; }
        public int Days { get; set; }
        public bool AdvanceSearch { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
    }
}
