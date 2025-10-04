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
            var forum = _forumRepository.GetAll().FirstOrDefault(f => f.Location.Id == forumLocationId);
            var forumLocation = _locationRepository.GetFullLocationById(forum.Location.Id);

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
            if (string.IsNullOrWhiteSpace(newCommentText) || newCommentText == "Unesite komentar")
                return (false, null, null);

            var forum = _forumRepository.GetAll().FirstOrDefault(f => f.Location.Id == forumLocationId);
            if (forum == null) return (false, "Ne postoji forum za ovu lokaciju.", null);

            var forumLocation = _locationRepository.GetFullLocationById(forum.Location.Id);
            if (forumLocation == null) return (false, "Forum nema definisanu lokaciju.", null);


            if (!_commentService.DoesOwnerHaveAccommodationAtLocation(loggedInOwner, forumLocation))
                return (false, "Samo vlasnici sa smeštajem na ovoj lokaciji mogu ostaviti komentar.", null);

            var ownerComment = _commentService.CreateOwnerComment(loggedInOwner, forum, newCommentText);
            var dto = CommentDTO.FromModel(ownerComment);
            dto.CretorName = loggedInOwner.Username;

            if (selectedGuestComment != null)
                dto.RepliedToGuestName = selectedGuestComment.CretorName;

            return (true, null, dto);
        }
    }
}
