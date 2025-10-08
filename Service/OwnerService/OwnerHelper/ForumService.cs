using BookingApp.Model.GuestModel;
using BookingApp.Repository;
using BookingApp.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookingApp.Model;
using BookingApp.Model.GuestModel;
namespace BookingApp.Service.OwnerService.OwnerHelper
{
    public class ForumService
    {
        private readonly User _loggedInUser;

        public ForumService(User loggedInUser)
        {
            _loggedInUser = loggedInUser;
        }

        public ForumPostItemViewModel CreateForumPostViewModel(
            Forum forum,
            List<Comment> comments,
            List<Location> locations,
            UserRepository userRepo)
        {
            SetForumLocation(forum, locations);

            var forumComments = comments.Where(c => c.Forum.Id == forum.Id).ToList();
            var (ownerComments, guestComments) = SplitComments(forumComments);

            var forumVM = new ForumPostItemViewModel
            {
                ForumId = forum.Id,
                LocationId = forum.Location?.Id ?? 0,
                Status = GetForumStatus(ownerComments.Count, guestComments.Count),
                Location = FormatLocation(forum.Location),
                OwnerComments = ownerComments.Count,
                GuestComments = guestComments.Count,
                CommentText = GetCommentText(forum)
            };

            AddCommentsToForumVM(forumVM, guestComments, false, userRepo);
            AddCommentsToForumVM(forumVM, ownerComments, true, userRepo);

            return forumVM;
        }

        private void SetForumLocation(Forum forum, List<Location> locations)
        {
            if (forum.Location == null) return;
            forum.Location = locations.FirstOrDefault(l => l.Id == forum.Location.Id);
        }

        private (List<Comment> ownerComments, List<Comment> guestComments) SplitComments(List<Comment> forumComments)
        {
            var ownerComments = forumComments.Where(c => c.IsMarkedOwner).ToList();
            var guestComments = forumComments.Where(c => !c.IsMarkedOwner).ToList();
            return (ownerComments, guestComments);
        }

        private string GetForumStatus(int ownerCount, int guestCount)
        {
            return (ownerCount >= 10 && guestCount >= 20) ? "KORISTAN" : "";
        }

        private string FormatLocation(Location location)
        {
            if (location == null) return "Nepoznata lokacija";
            return $"{location.City}, {location.Country}";
        }

        private string GetCommentText(Forum forum)
        {
            if (forum.IsClosed)
                return "Omogućen samo pregled";

            if (forum.Location != null && _loggedInUser != null)
            {
                var commentService = new BookingApp.Service.GuestService.CommentService();
                bool hasAccommodation = commentService.DoesOwnerHaveAccommodationAtLocation(_loggedInUser, forum.Location);

                if (!hasAccommodation)
                    return $"Nemate smeštaj u lokaciji {forum.Location.City}";
            }

            return "Možete ostaviti komentar.";
        }

        private void AddCommentsToForumVM(ForumPostItemViewModel forumVM, List<Comment> comments, bool isOwner, UserRepository userRepo)
        {
            foreach (var c in comments)
            {
                var user = userRepo.GetById(c.AuthorId);
                var commentVM = new CommentItemViewModel
                {
                    CommentText = c.Text,
                    OwnerName = user?.Username ?? "Nepoznat",
                    IsOwnerComment = isOwner
                };
                if (isOwner)
                    forumVM.OwnerCommentsList.Add(commentVM);
                else
                    forumVM.GuestCommentsList.Add(commentVM);
            }
        }
    }

}
