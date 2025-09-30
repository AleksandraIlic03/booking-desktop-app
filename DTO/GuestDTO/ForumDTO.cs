using BookingApp.DTO.OwnerDTO;
using BookingApp.Model;
using BookingApp.Model.GuestModel;
using BookingApp.Repository;
using OpenTK.Audio.OpenAL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.DTO.GuestDTO
{
    public class ForumDTO : INotifyPropertyChanged
    {
        public int Id { get; set; }

        private LocationDTO _location = new LocationDTO();
        public LocationDTO Location
        {
            get => _location;
            set
            {
                _location = value;
                OnPropertyChanged(nameof(Location));
            }
        }

        private string _comment;
        public string Comment
        {
            get => _comment;
            set
            {
                _comment = value;
                OnPropertyChanged(nameof(Comment));
            }
        }
        public User Creator { get; set; }
        public int ReplyCount { get; set; }

        private bool _isClosed;
        public bool IsClosed
        {
            get => _isClosed;
            set
            {
                _isClosed = value;
                OnPropertyChanged(nameof(IsClosed));
            }
        }
        public bool IsMarked { get; set; } = false;
        public DateTime CreateAt { get; set; }
        public List<CommentDTO> Comments { get; set; } = new List<CommentDTO>();

        public static ForumDTO FromModel(Forum forum, int replyCount)
        {
            UserRepository _userRepository = new UserRepository();
            LocationRepository _locationRepository = new LocationRepository();
            var loc = _locationRepository.GetById(forum.LocationId);
            return new ForumDTO
            {
                Id = forum.Id,
                Location = LocationDTO.FromModel(loc),
                Creator = _userRepository.GetById(forum.CreatorId),
                CreateAt = DateTime.Now,
                ReplyCount = replyCount,
                IsClosed = forum.IsClosed,
                IsMarked = forum.IsMarked
            };
        }

        public Forum FromDTO()
        {
            return new Forum
            {
                Id = this.Id,
                LocationId = this.Location.Id,
                CreatorId = this.Creator.Id,
                IsClosed = this.IsClosed,
                CreatedAt = this.CreateAt,
                Comments = this.Comments.Select(comementDTO => comementDTO.FromDTO()).ToList(),
                IsMarked = this.IsMarked
            };
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

    }
}
