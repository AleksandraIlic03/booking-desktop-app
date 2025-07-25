using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.Model.GuideModel
{
    public class KeyPoint
    {
        public int Order { get; set; }
        public string Name { get; set; } = "";

        public string ToCSV() => $"{Order}^{Name}";

        public static KeyPoint FromCSV(string s)
        {
            var parts = s.Split('^');
            return new KeyPoint { Order = Convert.ToInt32(parts[0]), Name = parts[1] };
        }

        public override string ToString()
        {
            return $"{Order}. {Name}";
        }
    }
}
