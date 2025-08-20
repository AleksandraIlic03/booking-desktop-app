using BookingApp.Model.TouristModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.Model.GuideModel
{
    public class TouristAttendance
    {
        public TouristInfo Tourist { get; set; }
        public KeyPoint JoinedAt { get; set; }

        public TouristAttendance() { }

        public TouristAttendance(TouristInfo tourist, KeyPoint joinedAt)
        {
            Tourist = tourist;
            JoinedAt = joinedAt;
        }

        public string ToCSV()
        {
            return $"{Tourist.ToCSV()}#{JoinedAt.ToCSV()}";
        }

        public static TouristAttendance FromCSV(string s)
        {
            var parts = s.Split('#');
            return new TouristAttendance(TouristInfo.FromCSV(parts[0]), KeyPoint.FromCSV(parts[1]));
        }
    }
}
