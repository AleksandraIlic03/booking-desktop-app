using BookingApp.Model.GuestModel;
using BookingApp.Model;
using System;
using BookingApp.Repository;
using PdfSharp.Snippets;
using System.ComponentModel;

namespace BookingApp.DTO.GuestDTO
{
    public class CommentDTO : INotifyPropertyChanged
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

        public string NotVisited { get; set; } = string.Empty;
        public string RepliedToGuestName { get; set; }  
        private bool _isSelected;
        public bool IsSelected
        {
            get => _isSelected;
            set { _isSelected = value; OnPropertyChanged(nameof(IsSelected)); }
        }

        private int _reportCount;
        public int ReportCount
        {
            get => _reportCount;
            set
            {
                if (_reportCount != value)
                {
                    _reportCount = value;
                    OnPropertyChanged(nameof(ReportCount)); // Ključno obaveštenje
                }
            }
        }

     
        public Comment FromDTO()
        {
            return new Comment
            {
                Id = this.Id,
                Forum = this.Forum.FromDTO(),
                AuthorId = this.CretorId,
                Text = this.Text,
                CreatedAt = this.CreatedAt,
                IsMarkedGuest = this.IsMarkedGuest,
                IsMarkedOwner = this.IsMarkedOwner,
                ReportCount = this.ReportCount
            };
        }
        public static CommentDTO FromModel(Comment comment)
        {
            if (comment == null) return null;

            UserRepository userRepository = new UserRepository();
            var creator = userRepository.GetById(comment.AuthorId);

            return new CommentDTO
            {
                Id = comment.Id,
                Forum = comment.Forum == null
                    ? null
                    : new ForumDTO { Id = comment.Forum.Id },
                CretorId = comment.AuthorId,
                Cretor = creator,
                CretorName = creator?.Username ?? "Nepoznat",
                Text = comment.Text,
                CreatedAt = comment.CreatedAt,
                CreatorRole = creator?.Role,
                IsMarkedGuest = comment.IsMarkedGuest,
                IsMarkedOwner = comment.IsMarkedOwner,
                ReportCount = comment.ReportCount
            };
        }


        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string prop) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
    }
}
