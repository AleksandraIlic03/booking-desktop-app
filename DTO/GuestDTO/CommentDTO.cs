using BookingApp.Model.GuestModel;
using BookingApp.Model;
using System;
using BookingApp.Repository;
using PdfSharp.Snippets;

namespace BookingApp.DTO.GuestDTO
{
    public class CommentDTO
    {
        public int Id { get; set; }
        public ForumDTO Forum { get; set; }
        public string CretorName { get; set; }
        public int CretorId { get; set; }
        public User Cretor { get; set; }
        public string CreatorRole {  get; set; }
        public string Text { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsMarkedGuest { get; set; }
        public bool IsMarkedOwner { get; set; }

        public bool IsOwner { get; set; }

        public Comment FromDTO()
        {
            return new Comment
            {
                Id = this.Id,
                Forum = this.Forum.FromDTO(),
                GuestId = this.CretorId,
                Text = this.Text,
                CreatedAt = this.CreatedAt,
                IsMarkedGuest = this.IsMarkedGuest,
                IsMarkedOwner = this.IsMarkedOwner
            };
        }
        public static CommentDTO FromModel(Comment comment)
        {
            if (comment == null) return null;

            UserRepository userRepository = new UserRepository();
            var creator = userRepository.GetById(comment.GuestId);

            return new CommentDTO
            {
                Id = comment.Id,
                Forum = comment.Forum == null
                    ? null
                    : new ForumDTO { Id = comment.Forum.Id }, 
                CretorId = comment.GuestId,
                Cretor = creator,
                Text = comment.Text,
                CreatedAt = comment.CreatedAt,
                CreatorRole = creator?.Role,  
                IsMarkedGuest = comment.IsMarkedGuest,
                IsMarkedOwner = comment.IsMarkedOwner
            };
        }

    }
}
