using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookingApp.Model.OwnerModel;
using BookingApp.Serializer;


namespace BookingApp.Model
{
    public class OwnerReview : ISerializable
    {
        public int Id { get; set; }
        public int ReservationId { get; set; }
        public int Cleanliness { get; set; }
        public int OwnerBehavior { get; set; } 
        public string Comment { get; set; }
        public List<Image> Images { get; set; } = new List<Image>();
        public DateTime ReviewDate { get; set; }

        public void FromCSV(string[] values)
        {
            Id = int.Parse(values[0]);
            ReservationId = int.Parse(values[1]);
            Cleanliness = int.Parse(values[2]);
            OwnerBehavior = int.Parse(values[3]);
            Comment = values[4];
            Images = values[5]
                .Split('|', StringSplitOptions.RemoveEmptyEntries)
                .Select(path => new Image { Path = path })
                .ToList();
            ReviewDate = DateTime.Parse(values[6]);
        }


        public string[] ToCSV()
        {
            return new string[]
            {
                Id.ToString(),
                ReservationId.ToString(),
                Cleanliness.ToString(),
                OwnerBehavior.ToString(),
                Comment ?? "",
                string.Join("|", Images.Select(img => img.Path)),
                ReviewDate.ToString("yyyy-MM-dd") 
            };
        }
    }
}
