using BookingApp.Model.GuestModel;
using BookingApp.Repository.GuestRepository;
using BookingApp.Model;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows.Data;
using System.Windows.Input;
using BookingApp.Repository;
using System.Collections.Generic;
namespace BookingApp.ViewModels
{
    public class ForumViewModel
    {
        private readonly ForumRepository _forumRepository;
        private readonly CommentRepository _commentRepository;
        private readonly LocationRepository _locationRepository;
        private readonly User _loggedInUser;
        public ObservableCollection<ForumPostItemViewModel> ForumPosts { get; set; }
        public ICollectionView ForumPostsView { get; }
        public ICommand OpenForumCommand { get; }
        public ForumViewModel(User loggedInUser)
        {
            _loggedInUser = loggedInUser;
            _forumRepository = new ForumRepository();
            _commentRepository = new CommentRepository();
            _locationRepository = new LocationRepository();
            ForumPosts = new ObservableCollection<ForumPostItemViewModel>();
            LoadData();
            ForumPostsView = CollectionViewSource.GetDefaultView(ForumPosts);
        }
        private void LoadData()
        {
            ForumPosts.Clear();
            var forums = _forumRepository.GetAll();
            var comments = _commentRepository.GetAll();
            var locations = _locationRepository.GetAll();
            var userRepo = new UserRepository();
            foreach (var forum in forums)
            {
                var forumVM = CreateForumPostViewModel(forum, comments, locations, userRepo);
                ForumPosts.Add(forumVM);
            }
        }
        private ForumPostItemViewModel CreateForumPostViewModel(Forum forum, List<Comment> comments, List<Location> locations, UserRepository userRepo)
        {
            forum.Location = forum.Location != null ? locations.FirstOrDefault(l => l.Id == forum.Location.Id) : null;
            var forumComments = comments.Where(c => c.Forum.Id == forum.Id).ToList();
            var ownerComments = forumComments.Where(c => c.IsMarkedOwner).ToList();
            var guestComments = forumComments.Where(c => !c.IsMarkedOwner).ToList();
            string status = (ownerComments.Count >= 10 && guestComments.Count >= 20) ? "KORISTAN" : "";
            string commentText = GetCommentText(forum);
            var forumVM = new ForumPostItemViewModel
            {
                ForumId = forum.Id,
                LocationId = forum.Location?.Id ?? 0,
                Status = status,
                Location = forum.Location != null ? $"{forum.Location.City}, {forum.Location.Country}" : "Nepoznata lokacija",
                OwnerComments = ownerComments.Count,
                GuestComments = guestComments.Count,
                CommentText = commentText
            };

            AddCommentsToForumVM(forumVM, guestComments, false, userRepo);
            AddCommentsToForumVM(forumVM, ownerComments, true, userRepo);
            return forumVM;
        }
        private string GetCommentText(Forum forum)
        {
            if (forum.IsClosed)
                return "Omogućen samo pregled";

            // Proveri da li vlasnik ima smeštaj na lokaciji foruma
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

        public void FilterByLocation(string searchText)
        {
            if (string.IsNullOrWhiteSpace(searchText))
            {
                ForumPostsView.Filter = null;
            }
            else
            {
                ForumPostsView.Filter = obj =>
                {
                    if (obj is ForumPostItemViewModel post)
                        return post.Location.IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0;
                    return false;
                };
            }
            ForumPostsView.Refresh();
        }
    }
    public class ForumPostItemViewModel
    {
        public int ForumId { get; set; }
        public int LocationId { get; set; }
        public string Status { get; set; }
        public string Location { get; set; }
        public int OwnerComments { get; set; }
        public int GuestComments { get; set; }
        public string CommentText { get; set; }
        public ObservableCollection<CommentItemViewModel> GuestCommentsList { get; set; } = new();
        public ObservableCollection<CommentItemViewModel> OwnerCommentsList { get; set; } = new();
        public string CommentsInfo => $"Vlasnika: {OwnerComments}, Gostiju: {GuestComments}";
    }
    public class CommentItemViewModel
    {
        public string CommentText { get; set; }
        public string OwnerName { get; set; } 
        public bool IsOwnerComment { get; set; }
        public string RepliedToGuestName { get; set; }
    }
    public class RelayCommand : ICommand
    {
        private readonly Action<object> _execute;
        private readonly Predicate<object> _canExecute;
        public event EventHandler CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }
        public RelayCommand(Action<object> execute, Predicate<object> canExecute = null)
        {
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }
        public bool CanExecute(object parameter) => _canExecute == null || _canExecute(parameter);
        public void Execute(object parameter) => _execute(parameter);
    }
}
