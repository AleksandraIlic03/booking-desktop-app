using BookingApp.Model.TouristModel;
using BookingApp.Serializer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.Model
{
    public class TourReservation : ISerializable
    {
        public int Id { get; set; }
        public int TourId { get; set; }
        public List<TouristInfo> Tourists { get; set; }
        public DateTime ReservationDate { get; set; }
        public int TouristCount { get; set; }

        public TourReservation() { }

        public TourReservation(int tourId, List<TouristInfo> tourists, DateTime reservationDate, int touristCount)
        {
            TourId = tourId;
            Tourists = tourists;
            ReservationDate = reservationDate;
            TouristCount = touristCount;
        }


        public string[] ToCSV() {
            string[] csvValues =
            {
                Id.ToString(),
                TourId.ToString(),
                string.Join(";", Tourists.Select(t => t.ToCSV())),
                ReservationDate.ToString("yyyy-MM-ddTHH:mm"), 
                TouristCount.ToString()
            };

            return csvValues;
        }

        public void FromCSV(string[] values) { 
            Id = Convert.ToInt32(values[0]);
            TourId = Convert.ToInt32(values[1]);
            Tourists = values[2].Split(';')
                .Select(t => TouristInfo.FromCSV(t))
                .ToList();
            ReservationDate = DateTime.ParseExact(values[3], "yyyy-MM-ddTHH:mm", System.Globalization.CultureInfo.InvariantCulture);
            TouristCount = Convert.ToInt32(values[4]);
        }
    }
}
