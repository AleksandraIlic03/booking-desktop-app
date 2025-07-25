using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.Model.TouristModel
{
    public class Star
    {
        public string Icon { get; set; } // path to filled or empty star image
        public int Index { get; set; }   // 0 to 4
        public Star() { }
    }
}
