using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookingApp.Serializer;

namespace BookingApp.Model.OwnerModel
{
    public class CancelNotification : ISerializable
    {
        public int Id { get; set; }

        public int OwnerId { get; set; }   // Vlasnik koji prima obaveštenje
        public int ReservationId { get; set; }      // Za koji boravak je obaveštenje 

        public string Message { get; set; }
        public DateTime SentDate { get; set; } = DateTime.Now;
        public bool IsRead { get; set; } = false;

        public CancelNotification() { }

        public CancelNotification(int ownerId, int reservationId, string message, DateTime sentDate, bool isRead)
        {
            OwnerId = ownerId;
            ReservationId = reservationId;
            Message = message;
            SentDate = sentDate;
            IsRead = isRead;
        }
        

        public string[] ToCSV()
        {
            return new string[]
            {
                Id.ToString(),
                OwnerId.ToString(),
                ReservationId.ToString(),
                Message,
                SentDate.ToString("yyyy-MM-dd"),
                IsRead.ToString()
            };
        }

        public void FromCSV(string[] values)
        {
            Id = Convert.ToInt32(values[0]);
            OwnerId = Convert.ToInt32(values[1]);
            ReservationId = Convert.ToInt32(values[2]);
            Message = values[3];
            SentDate = DateTime.Parse(values[4]);
            IsRead = Convert.ToBoolean(values[5]);
        }

    }
}
