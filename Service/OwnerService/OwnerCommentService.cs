using BookingApp.DTO.GuestDTO;
using BookingApp.Model;
using BookingApp.Model.GuestModel;
using BookingApp.Repository;
using BookingApp.Repository.GuestRepository;
using BookingApp.Service.GuestService;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BookingApp.Service.OwnerService
{
    public class OwnerCommentService
    {
        private readonly CommentService _commentService = new CommentService();
        private readonly OwnerForumService _ownerForumService = new OwnerForumService();
        private readonly ForumRepository _forumRepository = new ForumRepository();
        private readonly LocationRepository _locationRepository = new LocationRepository();

        public (bool success, string message, CommentDTO reportedComment) ReportComment(CommentDTO commentToReport, User loggedInOwner, int forumLocationId)
        {
            var originalComment = _commentService.GetById(commentToReport.Id);
            if (originalComment == null) return (false, null, null);

            var forumLocation = _locationRepository.GetFullLocationById(forumLocationId);
            if (forumLocation == null)
                return (false, "Lokacija ne postoji.", null);

            if (originalComment.ReportedByOwnerIds != null && originalComment.ReportedByOwnerIds.Contains(loggedInOwner.Id))
                return (false, "Već ste prijavili ovaj komentar.", null);

            if (originalComment.IsMarkedOwner)
                return (false, "Ne možete prijaviti komentar vlasnika.", null);

            if (!_commentService.DoesOwnerHaveAccommodationAtLocation(loggedInOwner, forumLocation))
                return (false, "Samo vlasnici sa smeštajem na ovoj lokaciji mogu prijaviti komentare.", null);

            bool guestWasHere = _ownerForumService.HasGuestVisitedLocation(originalComment.AuthorId, forumLocationId);
            if (guestWasHere)
                return (false, "Gost je zaista boravio na ovoj lokaciji – komentar se ne može prijaviti.", null);

            _commentService.ReportComment(originalComment, loggedInOwner.Id);
            commentToReport.ReportCount++;
            return (true, $"Komentar korisnika {commentToReport.CretorName} je prijavljen. Trenutno prijava: {commentToReport.ReportCount}.", commentToReport);
        }

        public (bool success, string message, CommentDTO newComment) PostOwnerComment(User loggedInOwner, string newCommentText, CommentDTO selectedGuestComment, int forumLocationId)
        {
            System.Diagnostics.Debug.WriteLine($"\n=== POST OWNER COMMENT ===");
            System.Diagnostics.Debug.WriteLine($"Owner ID: {loggedInOwner.Id}, Username: {loggedInOwner.Username}");
            System.Diagnostics.Debug.WriteLine($"Forum Location ID: {forumLocationId}");

            if (string.IsNullOrWhiteSpace(newCommentText) || newCommentText == "Unesite komentar")
                return (false, null, null);

            var (forum, forumLocation, errorMessage) = GetForumAndLocation(forumLocationId);
            if (forum == null)
            {
                System.Diagnostics.Debug.WriteLine($"ERROR: {errorMessage}");
                return (false, errorMessage, null);
            }

            System.Diagnostics.Debug.WriteLine($"Forum found: ID={forum.Id}, Location={forumLocation.City}, {forumLocation.Country}");

            bool hasAccommodation = _commentService.DoesOwnerHaveAccommodationAtLocation(loggedInOwner, forumLocation);
            System.Diagnostics.Debug.WriteLine($"Has accommodation at location: {hasAccommodation}");

            if (!hasAccommodation)
            {
                System.Diagnostics.Debug.WriteLine("BLOCKED: Owner does not have accommodation at this location!");
                return (false, "Samo vlasnici sa smeštajem na ovoj lokaciji mogu ostaviti komentar.", null);
            }

            System.Diagnostics.Debug.WriteLine("SUCCESS: Creating comment...");
            return CreateOwnerCommentDTO(loggedInOwner, newCommentText, selectedGuestComment, forum);
        }

        private (Forum forum, Location location, string error) GetForumAndLocation(int forumLocationId)
        {
          
            var location = _locationRepository.GetFullLocationById(forumLocationId);
            if (location == null)
                return (null, null, "Lokacija ne postoji.");
           
            var forum = _forumRepository.GetAll().FirstOrDefault(f => f.Location.Id == forumLocationId);
            if (forum == null)
                return (null, location, "Ne postoji forum za ovu lokaciju.");

            return (forum, location, null);
        }
        private (bool success, string message, CommentDTO newComment) CreateOwnerCommentDTO(User owner, string text, CommentDTO replyTo, Forum forum)
        {
            var comment = _commentService.CreateOwnerComment(owner, forum, text);
            var dto = CommentDTO.FromModel(comment);
            dto.CretorName = owner.Username;

            if (replyTo != null)
                dto.RepliedToGuestName = replyTo.CretorName;

            return (true, null, dto);
        }
    }
}