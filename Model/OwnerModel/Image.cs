using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookingApp.Serializer;

namespace BookingApp.Model.OwnerModel
{
    public class Image : ISerializable
    {
        public int Id { get; set; }
        public string Path { get; set; }
        public int AccommodationId { get; set; }

        public Image() { }

        public Image(string path, int accommodationId)
        {
            Path = path;
            AccommodationId = accommodationId;
        }

        public string[] ToCSV()
        {
            return new string[] {
                Id.ToString(),
                Path,
                AccommodationId.ToString()
            };
        }

        public void FromCSV(string[] values)
        {
            Id = Convert.ToInt32(values[0]);
            Path = values[1];
            AccommodationId = Convert.ToInt32(values[2]);
        }
    }
}
