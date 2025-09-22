using BookingApp.Serializer;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BookingApp.Model.GuestModel
{
    public class Comment : ISerializable
    {
        public int Id { get; set; }
        public int ForumId { get; set; }
        public int GuestId { get; set; }
        public string Text { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsMarked { get; set; } = false;

        public string[] ToCSV()
        {
            return new string[]
            {
                Id.ToString(),
                ForumId.ToString(),
                GuestId.ToString(),
                Text,
                CreatedAt.ToString("yyyy-MM-dd"),
                IsMarked.ToString()
            };
        }

        public void FromCSV(string[] values)
        {
            Id = int.Parse(values[0]);
            ForumId = int.Parse(values[1]);
            GuestId = int.Parse(values[2]);
            Text = values[3];
            CreatedAt = DateTime.Parse(values[4]);
            IsMarked = bool.Parse(values[5]);
        }
    }
}
