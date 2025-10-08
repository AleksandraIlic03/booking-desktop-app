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
using BookingApp.Model.GuestModel;
using BookingApp.Model;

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
            return GuestHasReservationAtLocation(guestId, locationId);
        }

        private bool GuestHasReservationAtLocation(int guestId, int locationId)
        {
            var reservations = _reservationRepository.GetAll().Where(r => r.GuestId == guestId);
            foreach (var r in reservations)
            {
                var acc = _accommodationRepository.GetById(r.AccommodationId);
                if (acc?.Location?.Id == locationId)
                    return true;
            }
            return false;
        }
        public (List<CommentDTO> guestComments, List<CommentDTO> ownerComments) LoadComments(int locationId)
        {
            var allComments = _commentService.GetAll();
            var forum = _forumRepository.GetAll().FirstOrDefault(f => f.Location.Id == locationId);
            if (forum == null)
                return (new List<CommentDTO>(), new List<CommentDTO>());
            var forumComments = allComments.Where(c => c.Forum.Id == forum.Id).ToList();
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