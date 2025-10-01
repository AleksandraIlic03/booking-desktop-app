using BookingApp.Serializer;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BookingApp.Model.GuestModel
{
    public class Forum : ISerializable
    {
        public int Id { get; set; }
        public Location Location { get; set; } 
        public int CreatorId { get; set; } 
        public bool IsClosed { get; set; } = false; 
        public DateTime CreatedAt { get; set; }
        public List<Comment> Comments { get; set; } = new List<Comment>();
        public bool IsMarked { get; set; } = false;

        public string[] ToCSV()
        {
            return new string[]
            {
                Id.ToString(),
                Location.Id.ToString(),
                CreatorId.ToString(),
                IsClosed.ToString(),
                CreatedAt.ToString("yyyy-MM-dd"),
                string.Join(",", Comments.Select(com => com.Id)),
                IsMarked.ToString()
            };
        }


        public void FromCSV(string[] values)
        {
            Id = int.Parse(values[0]);
            int locationId = int.Parse(values[1]);
            Location = new Location { Id = locationId };
            CreatorId = int.Parse(values[2]);
            IsClosed = bool.Parse(values[3]);
            CreatedAt = DateTime.Parse(values[4]);
            Comments = values[5]
                .Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(idStr => new Comment { Id = int.Parse(idStr) })
                .ToList();
            IsMarked = bool.Parse(values[6]);
        }
    }
}
