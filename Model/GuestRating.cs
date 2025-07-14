using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookingApp.Serializer;

namespace BookingApp.Model
{
    public class GuestRating : ISerializable
    {
        public int Id { get; set; }

        public int RaterID { get; set; }       // ID vlasnika koji ocenjuje 
        public int GuestID { get; set; }       

        public int AccommodationId { get; set; }   // Smeštaj koji je ocenjen

        public int? Cleanliness { get; set; }
        public int? RuleRespect { get; set; }
        public string Comment { get; set; }

        public DateTime RatingDate { get; set; }   // Kada je ocena data
        public DateTime DeadlineDate { get; set; } // Rok do kog se može oceniti (EndDate boravka + 5 dana)

        public int StayId { get; set; }        // ID boravka koji je ocenjen

        public GuestRating() { }

        public GuestRating(int raterID, int guestID, int accommodationId, int cleanliness, int ruleRespect,
                           string comment, DateTime ratingDate, DateTime deadlineDate, int stayId)
        {
            RaterID = raterID;
            GuestID = guestID;
            AccommodationId = accommodationId;
            Cleanliness = cleanliness;
            RuleRespect = ruleRespect;
            Comment = comment;
            RatingDate = ratingDate;
            DeadlineDate = deadlineDate;
            StayId = stayId;
        }

        public string[] ToCSV()
        {
            return new string[]
            {
        Id.ToString(),
        RaterID.ToString(),
        GuestID.ToString(),
        AccommodationId.ToString(),
        Cleanliness?.ToString() ?? "",
        RuleRespect?.ToString() ?? "",
        Comment ?? "",
        RatingDate.ToString("yyyy-MM-dd"),
        DeadlineDate.ToString("yyyy-MM-dd"),
        StayId.ToString()
            };
        }

        public void FromCSV(string[] values)
        {
            Id = Convert.ToInt32(values[0]);
            RaterID = Convert.ToInt32(values[1]);
            GuestID = Convert.ToInt32(values[2]);
            AccommodationId = Convert.ToInt32(values[3]);

            Cleanliness = string.IsNullOrEmpty(values[4]) ? (int?)null : Convert.ToInt32(values[4]);
            RuleRespect = string.IsNullOrEmpty(values[5]) ? (int?)null : Convert.ToInt32(values[5]);

            Comment = values.Length > 6 ? values[6] : "";

            RatingDate = values.Length > 7 && !string.IsNullOrEmpty(values[7]) ? DateTime.Parse(values[7]) : DateTime.MinValue;
            DeadlineDate = values.Length > 8 && !string.IsNullOrEmpty(values[8]) ? DateTime.Parse(values[8]) : DateTime.MinValue;

            StayId = values.Length > 9 ? Convert.ToInt32(values[9]) : 0;
        }

    }
}
