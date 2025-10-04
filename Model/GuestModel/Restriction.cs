using System;
using System.Collections.Generic;
using System.Linq;
using BookingApp.Serializer;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.Model.GuestModel
{
    public class Restriction : ISerializable
    {
        public int Id { get; set; }
        public int MinimumDaysBeforeStart { get; set; } = 1;
        public int AccommodationId { get; set; }
        public Restriction() { }
        public string[] ToCSV()
        {
            return new string[]
            {
                Id.ToString(),
                MinimumDaysBeforeStart.ToString(),
                AccommodationId.ToString(),
            };
        }
        public void FromCSV(string[] values)
        {
            Id = int.Parse(values[0]);
            MinimumDaysBeforeStart = int.Parse(values[1]);
            AccommodationId = int.Parse(values[2]);
        }
        

    }
}
