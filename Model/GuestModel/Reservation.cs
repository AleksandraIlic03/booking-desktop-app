using BookingApp.Serializer;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BookingApp.Model.GuestModel
{
    public class Reservation : ISerializable
    {
        public int Id { get; set; }
        public int GuestId { get; set; }
        public int AccommodationId { get; set; }
        public DateTime StartDate { get; set; }
        public int NumberOfNights { get; set; }
        public int NumberOfGuests { get; set; }
        public bool IsReviewedByOwner { get; set; }
        public bool CanChangeDates { get; set; } = true;
        public bool IsCancel { get; set; } = false;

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
                else if (daysLeft == 1)
                    return "Rok: 1 dan";
                else
                    return $"Rok: {daysLeft} dana";
            }
        }




        private DateTime _endDate;
        public DateTime EndDate
        {
            get => StartDate.AddDays(NumberOfNights);
            set => _endDate = value;
        }




        public int RemainingDays
        {
            get
            {
                var daysLeft = (EndDate.Date.AddDays(5) - DateTime.Now.Date).Days;
                return daysLeft < 0 ? 0 : daysLeft;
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
            NumberOfNights.ToString(),
            NumberOfGuests.ToString(),
            IsReviewedByOwner.ToString(), // EndDate
            CanChangeDates.ToString(),
            IsCancel.ToString()
            };
        }


        public void FromCSV(string[] values)
        {
            Id = int.Parse(values[0]);
            GuestId = int.Parse(values[1]);
            AccommodationId = int.Parse(values[2]);
            StartDate = DateTime.Parse(values[3]);
            NumberOfNights = int.Parse(values[4]);
            NumberOfGuests = int.Parse(values[5]);
            IsReviewedByOwner = bool.Parse(values[6]);
            CanChangeDates = bool.Parse(values[7]);
            IsCancel = bool.Parse(values[8]);
            // EndDate se automatski računa, ne čita se iz CSV
        }

        public List<DateTime> ReservedDates =>
            Enumerable.Range(0, NumberOfNights).Select(i => StartDate.AddDays(i)).ToList();
    }
}
