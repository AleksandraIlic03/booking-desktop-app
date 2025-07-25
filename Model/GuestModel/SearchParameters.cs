using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.Model.GuestModel
{
    public class SearchParameters
    {
        public string Name { get; set; }
        public string City { get; set; }
        public string Country { get; set; }
        public string Type { get; set; }
        public int Guests { get; set; }
        public int Days { get; set; }

        public override string ToString()
        {
            return $"Name={Name}; City={City}; Country={Country}; Type={Type}; Guests={Guests}; Days={Days}";
        }
    }
}
