using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookingApp.Serializer;

namespace BookingApp.Model
{
    public class GuestStay : ISerializable
    {
        public int Id { get; set; }

        public int GuestId { get; set; }               
        public  int AccommodationId { get; set; }   

        public DateTime StartDate { get; set; }       // Početak boravka
        public DateTime EndDate { get; set; }         // Kraj boravka

        public bool IsReviewedByOwner { get; set; }   // Da li je vlasnik ocenio gosta

        public string GuestName { get; set; }

        public string AccommodationName { get; set; }


        public GuestStay() { }

        public GuestStay(int id, int guestId, int accommodationId, DateTime startDate, DateTime endDate)
        {
            Id = id;
            GuestId = guestId;
            AccommodationId = accommodationId;
            StartDate = startDate;
            EndDate = endDate;
            IsReviewedByOwner = false;
        }

        // Da li je boravak završen (datum kraja je prošao)
        public bool IsCompleted()
        {
            return DateTime.Now > EndDate;
        }

        // Da li vlasnik još može da oceni gosta (u roku 5 dana nakon kraja i ako nije već ocenjen)
        public bool CanBeReviewed()
        {
            var deadline = EndDate.AddDays(5);
            return DateTime.Now <= deadline && !IsReviewedByOwner;
        }

        public int RemainingDays
        {
            get
            {
                var daysLeft = (EndDate.Date.AddDays(5) - DateTime.Now.Date).Days;
                return daysLeft < 0 ? 0 : daysLeft;
            }
        }
        public string DateRangeDisplay
        {
            get
            {
                return $"{StartDate:yyyy-MM-dd} - {EndDate:yyyy-MM-dd}";
            }
        }
        public string StartDateFormatted => StartDate.ToString("yyyy-MM-dd");
        public string EndDateFormatted => EndDate.ToString("yyyy-MM-dd");

        public string RatingDeadlineInfo
        {
            get
            {
                if (IsReviewedByOwner)
                    return "Gost je već ocenjen.";

                var daysLeft = (EndDate.Date.AddDays(5) - DateTime.Now.Date).Days;

                if (daysLeft < 0)
                    return "Rok za ocenjivanje je istekao.";
                else if (daysLeft == 0)
                    return "Danas je poslednji dan za ocenjivanje!";
                else
                    return $"Preostalo dana za ocenjivanje: {daysLeft}";
            }
        }

        public string[] ToCSV()
        {
            return new string[]
            {
                Id.ToString(),
                GuestId.ToString(),
                AccommodationId.ToString(),
                StartDate.ToString("yyyy-MM-dd"),
                EndDate.ToString("yyyy-MM-dd"),
                IsReviewedByOwner.ToString()
            };
        }

        public void FromCSV(string[] values)
        {
            Id = Convert.ToInt32(values[0]);
            GuestId = Convert.ToInt32(values[1]);
            AccommodationId = Convert.ToInt32(values[2]);
            StartDate = DateTime.Parse(values[3]);
            EndDate = DateTime.Parse(values[4]);
            IsReviewedByOwner = Convert.ToBoolean(values[5]);
        }
    }
}
