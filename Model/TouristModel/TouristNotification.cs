using BookingApp.Serializer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.Model.TouristModel
{
    public class TouristNotification : ISerializable
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Message { get; set; }
        public DateTime Date { get; set; }

        public TouristNotification() { }
        public TouristNotification(int id,string title, string message, DateTime date)
        {
            Id = id;
            Title = title;
            Message = message;
            Date = date;
        }

        public string[] ToCSV()
        {
            string[] csvValues =
            {
                Id.ToString(),
                Title.ToString(),
                Message,
                Date.ToString("yyyy-MM-ddTHH:mm")
            };
            return csvValues;
        }

        public void FromCSV(string[] values)
        {
            Id = Convert.ToInt32(values[0]);
            Title = values[1];
            Message = values[2];
            Date = DateTime.ParseExact(values[3], "yyyy-MM-ddTHH:mm", System.Globalization.CultureInfo.InvariantCulture);
        }
    }
}
