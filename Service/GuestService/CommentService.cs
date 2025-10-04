using BookingApp.DTO.GuestDTO;
using BookingApp.Model.GuestModel;
using BookingApp.Model;
using BookingApp.Repository.GuestRepository;
using BookingApp.Repository.OwnerRepository;
using BookingApp.Service.OwnerService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace BookingApp.Service.GuestService
{
    internal class CommentService
    {
        private readonly CommentRepository _commentRepository = new CommentRepository();
        private readonly ReservationService _reservationService = new ReservationService();
        private readonly ImageRepository _imageRepository = new ImageRepository();
        private readonly AccommodationService _accommodationService = new AccommodationService();
        public IEnumerable<Comment> GetAll()
        {
            return _commentRepository.GetAll();
        }
        public Comment GetById(int id)
        {
            return _commentRepository.GetById(id);
        }

        public void Add(Comment comment)
        {
            _commentRepository.Add(comment);
        }
        public List<CommentDTO> MapCommentsToDTOs(IEnumerable<Comment> comments, int locationId)
        {
            var dtos = new List<CommentDTO>();

            foreach (var comment in comments)
            {
                var dto = CommentDTO.FromModel(comment);
                if (dto.Cretor?.ProfilePhoto != null)
                {
                    dto.Cretor.ProfilePhoto = _imageRepository.GetById(dto.Cretor.ProfilePhoto.Id);
                }
                comment.IsMarkedGuest = dto.IsMarkedGuest = HasGuestStayedAtLocation(comment.AuthorId, locationId);
                _commentRepository.Update(comment);
                dtos.Add(dto);
            }

            return dtos;
        }
        public Comment CreateInitialComment(User user, Forum forum, string commentText)
        {
            var comment = new Comment
            {
                AuthorId = user.Id,
                Forum = forum,
                Text = commentText,
                CreatedAt = DateTime.Now,
                IsMarkedGuest = HasGuestStayedAtLocation(user.Id, forum.Location.Id)
            };

            _commentRepository.Add(comment);
            return comment;
        }
        public bool HasGuestStayedAtLocation(int guestId, int locationId)
        {
            var reservations = _reservationService.GetAll()
                .Where(r => r.GuestId == guestId);

            foreach (var reservation in reservations)
            {
                var accommodation = _accommodationService.GetById(reservation.AccommodationId);
                if (accommodation != null && accommodation.Location.Id == locationId)
                    return true;
            }

            return false;
        }
        public Comment CreateOwnerComment(User owner, Forum forum, string text)
        {
            var comment = new Comment
            {
                AuthorId = owner.Id,
                Forum = forum,
                Text = text,
                CreatedAt = DateTime.Now,
                IsMarkedOwner = true 
            };

            _commentRepository.Add(comment);
            return comment;
        }
        public bool DoesOwnerHaveAccommodationAtLocation(User owner, Location location)
        {
            var accommodationRepo = new AccommodationRepository();
            var allAccommodations = accommodationRepo.GetAll();

            var ownerAccs = allAccommodations.Where(a => a.OwnerId == owner.Id).ToList();

            System.Diagnostics.Debug.WriteLine($"===== DEBUG =====");
            System.Diagnostics.Debug.WriteLine($"Vlasnik: {owner.Username} (ID: {owner.Id})");
            System.Diagnostics.Debug.WriteLine($"Tražena lokacija: {location.City}, {location.Country} (ID: {location.Id})");
            System.Diagnostics.Debug.WriteLine($"Broj smeštaja vlasnika: {ownerAccs.Count}");

            foreach (var acc in ownerAccs)
            {
                if (acc.Location != null)
                {
                    System.Diagnostics.Debug.WriteLine($"  Smeštaj '{acc.Name}': {acc.Location.City}, {acc.Location.Country} (ID: {acc.Location.Id})");
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine($"  Smeštaj '{acc.Name}': Location je NULL!");
                }
            }

            bool result = allAccommodations.Any(a =>
                a.OwnerId == owner.Id &&
                a.Location != null &&
                a.Location.Id == location.Id
            );

            System.Diagnostics.Debug.WriteLine($"Rezultat: {result}");
            System.Diagnostics.Debug.WriteLine($"=================");

            return result;
        }
        public void ReportComment(Comment comment, int ownerId)
        {
            comment.ReportCount++;
            if (!comment.ReportedByOwnerIds.Contains(ownerId))
            {
                comment.ReportedByOwnerIds.Add(ownerId);
            }
            _commentRepository.Update(comment);
        }
    }
}
