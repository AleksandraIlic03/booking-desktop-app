using BookingApp.Serializer;
using System;

namespace BookingApp.Model.OwnerModel
{
    public class ForumNotification : ISerializable
    {
        public int Id { get; set; }
        public int OwnerId { get; set; }
        public string Message { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsRead { get; set; }

  
        public string[] ToCSV()
        {
            return new string[]
            {
                Id.ToString(),
                OwnerId.ToString(),
                Message,
                CreatedAt.ToString("yyyy-MM-dd HH:mm:ss"), 
                IsRead.ToString()
            };
        }

       
        public void FromCSV(string[] values)
        {
            if (values.Length < 5) return;
            Id = int.Parse(values[0]);
            OwnerId = int.Parse(values[1]);
            Message = values[2];
            CreatedAt = DateTime.Parse(values[3]);
            IsRead = bool.Parse(values[4]);
        }
    }
}
