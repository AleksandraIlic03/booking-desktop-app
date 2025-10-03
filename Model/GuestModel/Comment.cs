using BookingApp.Serializer;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BookingApp.Model.GuestModel
{
    public class Comment : ISerializable
    {
        public int Id { get; set; }
        public Forum Forum { get; set; }
        public int AuthorId { get; set; }
        public string Text { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsMarkedGuest { get; set; } = false;
        public bool IsMarkedOwner { get; set; } = false;
        public int ReportCount { get; set; } = 0;

        public string[] ToCSV()
        {
            return new string[]
            {
                Id.ToString(),
                Forum.Id.ToString(),
                AuthorId.ToString(),
                Text.Replace("\r\n", "\\n").Replace("\n", "\\n"),
                CreatedAt.ToString("yyyy-MM-dd"),
                IsMarkedGuest.ToString(),
                IsMarkedOwner.ToString(),
                ReportCount.ToString()
            };
        }

        public void FromCSV(string[] values)
        {
            Id = int.Parse(values[0]);
            int forumId = int.Parse(values[1]);
            Forum = new Forum { Id = forumId };
            AuthorId = int.Parse(values[2]);
            Text = values[3].Replace("\\n", "\r\n");
            CreatedAt = DateTime.Parse(values[4]);
            IsMarkedGuest = bool.Parse(values[5]);
            IsMarkedOwner = bool.Parse(values[6]);
            if (values.Length > 7)
                ReportCount = int.Parse(values[7]);
            else
                ReportCount = 0;
        }
    }
}
