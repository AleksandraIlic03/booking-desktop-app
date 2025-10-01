using BookingApp.Model.GuestModel;
using BookingApp.Model;
using BookingApp.Repository.GuestRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.DTO.GuestDTO
{
    public class CommentDTO
    {
        public int Id { get; set; }
        public int ForumId { get; set; }
        public string CretorName { get; set; }
        public int CretorId { get; set; }
        public User Cretor { get; set; }

        public string Text { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsMarked { get; set; }
        public bool IsOwner { get; set; }

        public Comment FromDTO()
        {
            return new Comment
            {
                Id = this.Id,
                ForumId = this.ForumId,
                GuestId = this.CretorId,
                Text = this.Text,
                CreatedAt = this.CreatedAt,
                IsMarked = this.IsMarked
            };
        }
    }
}
