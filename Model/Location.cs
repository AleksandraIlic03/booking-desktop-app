using BookingApp.Serializer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.Model
{
    public class Location
    {
        public string City { get; set; } = "";
        public string Country { get; set; } = "";

        public string ToCSV() => $"{City}^{Country}";

        public static Location FromCSV(string s)
        {
            var parts = s.Split('^');
            return new Location { City = parts[0], Country = parts[1] };
        }
        public override string ToString()
        {
            return $"{City}, {Country}";
        }
    }
}
