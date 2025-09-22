using BookingApp.DTO.OwnerDTO;
using BookingApp.Model;
using BookingApp.Model.GuestModel;
using BookingApp.Repository;
using OpenTK.Audio.OpenAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.DTO.GuestDTO
{
    public class ForumDTO
    {
        public int Id { get; set; }
        public LocationDTO Location { get; set; } = new LocationDTO();
        public User Creator { get; set; }
        public int ReplyCount { get; set; }
        public bool IsClosed { get; set; } = false;
        public string Comment { get; set; }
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
                IsClosed = forum.IsClosed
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
            };
        }

    }
}
