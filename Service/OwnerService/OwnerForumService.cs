using BookingApp.DTO.GuestDTO;
using BookingApp.Repository.GuestRepository;
using BookingApp.Repository.OwnerRepository;
using BookingApp.Repository;
using BookingApp.Service.GuestService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.Service.OwnerService
{
    public class OwnerForumService
    {
        private readonly CommentService _commentService = new CommentService();
        private readonly ReservationRepository _reservationRepository = new ReservationRepository();
        private readonly AccommodationRepository _accommodationRepository = new AccommodationRepository();
        private readonly ForumRepository _forumRepository = new ForumRepository();
        private readonly LocationRepository _locationRepository = new LocationRepository();

       
        public bool HasGuestVisitedLocation(int guestId, int locationId)
        {
            var guestReservations = _reservationRepository.GetAll().Where(r => r.GuestId == guestId).ToList();
            var forum = _forumRepository.GetAll().FirstOrDefault(f => f.Location.Id == locationId);
            if (forum == null) return false;
            var forumLocation = _locationRepository.GetFullLocationById(forum.Location.Id);
            if (forumLocation == null) return false;
            foreach (var r in guestReservations)
            {
                var acc = _accommodationRepository.GetById(r.AccommodationId);
                if (acc?.Location == null) continue;
                if (acc.Location.Id == forumLocation.Id)
                    return true;
            }
            return false;
        }
        
        public (List<CommentDTO> guestComments, List<CommentDTO> ownerComments) LoadComments(int locationId)
        {
            var allComments = _commentService.GetAll();
            var forumComments = allComments.Where(c => c.Forum.Id == locationId).ToList();
            var guestComments = new List<CommentDTO>();
            var ownerComments = new List<CommentDTO>();
            foreach (var comment in forumComments)
            {
                var dto = CommentDTO.FromModel(comment);
                dto.IsSelected = false;
                if (!dto.IsMarkedOwner)
                {
                    bool guestWasHere = HasGuestVisitedLocation(comment.AuthorId, locationId);
                    if (!guestWasHere)
                        dto.NotVisited = "Nije bio na lokaciji!";
                    guestComments.Add(dto);
                }
                else
                {
                    ownerComments.Add(dto);
                }
            }
            return (guestComments, ownerComments);
        }
    }
}
