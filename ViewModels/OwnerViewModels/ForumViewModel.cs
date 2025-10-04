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
namespace BookingApp.ViewModels
{
    public class ForumViewModel
    {
        private readonly ForumRepository _forumRepository;
        private readonly CommentRepository _commentRepository;
        private readonly LocationRepository _locationRepository;

        public ObservableCollection<ForumPostItemViewModel> ForumPosts { get; set; }
        public ICollectionView ForumPostsView { get; }
        public ICommand OpenForumCommand { get; }
        public ForumViewModel()
        {
            _forumRepository = new ForumRepository();
            _commentRepository = new CommentRepository();
            _locationRepository = new LocationRepository();
            ForumPosts = new ObservableCollection<ForumPostItemViewModel>();
            LoadData();
            OpenForumCommand = new RelayCommand(OpenForum);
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
                forum.Location = forum.Location != null
                    ? locations.FirstOrDefault(l => l.Id == forum.Location.Id)
                    : null;
                var forumComments = comments.Where(c => c.Forum.Id == forum.Id).ToList();
                var ownerComments = forumComments.Where(c => c.IsMarkedOwner).ToList();
                var guestComments = forumComments.Where(c => !c.IsMarkedOwner).ToList();
                string status = (ownerComments.Count >= 10 && guestComments.Count >= 20) ? "KORISTAN" : "";
                var forumVM = new ForumPostItemViewModel
                {
                    ForumId = forum.Id,                   
                    LocationId = forum.Location?.Id ?? 0,
                    Status = status,
                    Location = forum.Location != null
                        ? $"{forum.Location.City}, {forum.Location.Country}"
                        : "Nepoznata lokacija",
                    OwnerComments = ownerComments.Count,
                    GuestComments = guestComments.Count,
                    CommentText = forum.IsClosed ? "Omogućen samo pregled" : "Možete ostaviti komentar."
                };
                foreach (var c in guestComments)
                {
                    var user = userRepo.GetById(c.AuthorId);
                    forumVM.GuestCommentsList.Add(new CommentItemViewModel
                    {
                        CommentText = c.Text,
                        OwnerName = user?.Username ?? "Nepoznat",
                        IsOwnerComment = false
                    });
                }
                foreach (var c in ownerComments)
                {
                    var user = userRepo.GetById(c.AuthorId);
                    forumVM.OwnerCommentsList.Add(new CommentItemViewModel
                    {
                        CommentText = c.Text,
                        OwnerName = user?.Username ?? "Nepoznat",
                        IsOwnerComment = true
                    });
                }
                ForumPosts.Add(forumVM);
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
        private void OpenForum(object parameter)
        {
            if (parameter is ForumPostItemViewModel post)
            {
               
            }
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
