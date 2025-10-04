using BookingApp.DTO.GuestDTO;
using BookingApp.Model;
using BookingApp.Model.GuestModel;
using BookingApp.Repository.GuestRepository;
using BookingApp.Repository.OwnerRepository;
using BookingApp.Service.OwnerService;
using System;
using System.Collections.Generic;
using System.Linq;
using BookingApp.Service.OwnerService;
namespace BookingApp.Service.GuestService

{
    class ForumService
    {
        private readonly ForumRepository _forumRepository = new ForumRepository();
        private readonly CommentService _commentService = new CommentService();
        private readonly ImageRepository _imageRepository = new ImageRepository();
        private readonly NotificationService _notificationService = new NotificationService(); 
        private readonly ForumNotificationService _forumNotificationService;


        public ForumService()
        {
           
            _forumNotificationService = new ForumNotificationService(_notificationService);
        }
        public IEnumerable<Forum> GetAll()
        {
            return _forumRepository.GetAll();
        }

        public Forum GetById(int id)
        {
            return _forumRepository.GetById(id);
        }

        public void Add(Forum forum)
        {
            _forumRepository.Add(forum);
        }
        public ForumNotificationService GetNotificationService()
        {
            return _forumNotificationService;
        }
        public void Update(Forum forum)
        {
            _forumRepository.Update(forum);
        }
        public IEnumerable<ForumDTO> MapForumsToDTOs(IEnumerable<Forum> forums)
        {
            var comments = _commentService.GetAll().ToList();

            return forums.Select(f =>
            {
                var replyCount = comments.Count(c => c.Forum.Id == f.Id);
                var dto = ForumDTO.FromModel(f, replyCount);
                dto.Creator.ProfilePhoto = _imageRepository.GetById(dto.Creator.ProfilePhoto.Id);
                return dto;

            });
        }
        public Forum UpdateForumMarkedStatus(Forum forum, IEnumerable<Comment> comments)
        {
            int markedGuestCommentsCount = comments.Count(c => c.IsMarkedGuest);
            int markedOwnerCommentsCount = comments.Count(c => c.IsMarkedOwner);
            forum.IsMarked = (markedGuestCommentsCount >= 20 && markedOwnerCommentsCount >= 10);
            _forumRepository.Update(forum);
            return forum;
        }

        public Forum CreateForumWithComment(User creator, Location location, string commentText)
        {
            var forum = new Forum
            {
                CreatorId = creator.Id,
                Location = location,
                CreatedAt = DateTime.Now,
                IsClosed = false
            };

            _forumRepository.Add(forum);

            var initialComment = _commentService.CreateInitialComment(creator, forum, commentText);
            forum.Comments.Add(initialComment);

            _forumRepository.Update(forum);
            _forumNotificationService.NotifyOwnersAboutNewForum(forum);
            return forum;
        }
        public IEnumerable<(Forum forum, int commentCount)> GetOpenForumsWithCommentCounts()
        {
            var forums = _forumRepository.GetAll().Where(f => !f.IsClosed);
            var comments = _commentService.GetAll().ToList();

            return forums.Select(f => (f, comments.Count(c => c.Forum.Id == f.Id)));
        }
        public IEnumerable<ForumDTO> FilterForumsBySearchText(IEnumerable<ForumDTO> forums, string searchText)
        {
            if (string.IsNullOrWhiteSpace(searchText))
                return forums;

            return forums.Where(forum =>
                       forum.Location.City.Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
                       forum.Location.Country.Contains(searchText, StringComparison.OrdinalIgnoreCase))
                  .ToList();
        }

    }
}
