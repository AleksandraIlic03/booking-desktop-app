using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookingApp.Serializer;
using System;

namespace BookingApp.Model.OwnerModel
{
    public enum RequestStatus
    {
        Pending,
        Approved,
        Rejected
    }

    public class RescheduleRequest : ISerializable
    {
        public int RequestId { get; set; }
        public int ReservationId { get; set; }
        public int AccommodationId { get; set; }
        public int GuestId { get; set; }
        public DateTime OldStartDate { get; set; }
        public DateTime OldEndDate { get; set; }
        public DateTime NewStartDate { get; set; }
        public DateTime NewEndDate { get; set; }
        public DateTime RequestDate { get; set; }
        public RequestStatus Status { get; set; } = RequestStatus.Pending;
        public string OwnerComment { get; set; } = "";

       
        public bool AreNewDatesAvailable { get; set; } = true;

        public string NewDatesStatus => AreNewDatesAvailable ? "Dostupno" : "Zauzeto";


        public RescheduleRequest() { }

        public string[] ToCSV()
        {
            return new string[]
            {
                RequestId.ToString(),
                ReservationId.ToString(),
                AccommodationId.ToString(),
                GuestId.ToString(),
                OldStartDate.ToString("yyyy-MM-dd"),
                OldEndDate.ToString("yyyy-MM-dd"),
                NewStartDate.ToString("yyyy-MM-dd"),
                NewEndDate.ToString("yyyy-MM-dd"),
                RequestDate.ToString("yyyy-MM-dd"),
                Status.ToString(),
                OwnerComment ?? ""
            };
        }

        public void FromCSV(string[] values)
        {
            RequestId = int.Parse(values[0]);
            ReservationId = int.Parse(values[1]);
            AccommodationId = int.Parse(values[2]);
            GuestId = int.Parse(values[3]);
            OldStartDate = DateTime.Parse(values[4]);
            OldEndDate = DateTime.Parse(values[5]);
            NewStartDate = DateTime.Parse(values[6]);
            NewEndDate = DateTime.Parse(values[7]);
            RequestDate = DateTime.Parse(values[8]);
            Status = Enum.TryParse<RequestStatus>(values[9], out var status) ? status : RequestStatus.Pending;
            OwnerComment = values[10];
        }

        public void Approve()
        {
            Status = RequestStatus.Approved;
            if (string.IsNullOrEmpty(OwnerComment))
                OwnerComment = "Zahtev odobren.";
        }

        public void Reject(string comment)
        {
            Status = RequestStatus.Rejected;
            if (!string.IsNullOrEmpty(comment))
                OwnerComment = comment;
            else if (string.IsNullOrEmpty(OwnerComment))
                OwnerComment = "Zahtev odbijen."; 
        }

        public bool AreNewDatesValid()
        {
            return NewStartDate <= NewEndDate;
        }
    }
}

