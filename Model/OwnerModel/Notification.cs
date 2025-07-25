using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookingApp.Serializer;

namespace BookingApp.Model.OwnerModel
{
    public class Notification : ISerializable
    {
        public int Id { get; set; }

        public int ReceiverId { get; set; }   // Vlasnik koji prima obaveštenje
        public int StayId { get; set; }      // Za koji boravak je obaveštenje (opciono)

        public string Message { get; set; }
        public DateTime SentDate { get; set; }
        public bool IsRead { get; set; }

        public Notification() { }

        public Notification(int receiverId, int stayId, string message, DateTime sentDate, bool isRead)
        {
            ReceiverId = receiverId;
            StayId = stayId;
            Message = message;
            SentDate = sentDate;
            IsRead = isRead;
        }

        public string[] ToCSV()
        {
            return new string[]
            {
                Id.ToString(),
                ReceiverId.ToString(),
                StayId.ToString(),
                Message,
                SentDate.ToString("yyyy-MM-dd"),
                IsRead.ToString()
            };
        }

        public void FromCSV(string[] values)
        {
            Id = Convert.ToInt32(values[0]);
            ReceiverId = Convert.ToInt32(values[1]);
            StayId = Convert.ToInt32(values[2]);
            Message = values[3];
            SentDate = DateTime.Parse(values[4]);
            IsRead = Convert.ToBoolean(values[5]);
        }

    }
}
