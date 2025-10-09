using BookingApp.DTO.GuestDTO;
using System;
using System.Linq;
using System.Windows.Input;
using System.ComponentModel;
using BookingApp.Service.GuestService;
using BookingApp.Model.GuestModel;
using BookingApp.Repository.OwnerRepository;
using User = BookingApp.Model.User;
using BookingApp.Utill.GuestUtill;
using BookingApp.Repository;

namespace BookingApp.ViewModels.GuestViewModel
{
    public class OpenForumViewModel : INotifyPropertyChanged
    {
        private readonly CommentService _commentService = new CommentService();
        private readonly ForumService _forumService = new ForumService();
        private readonly ImageRepository _imageRepository = new ImageRepository();
        private readonly UserRepository _userRepository = new UserRepository();
        private User Creator;
        private Forum _forumModel;
        public string CreatorUsername => Creator.Username;
        public string CreatorPhotoPath => Creator.ProfilePhoto.Path;

        private string _newCommentText;
        public string NewCommentText
        {
            get => _newCommentText;
            set
            {
                if (_newCommentText != value)
                {
                    _newCommentText = value;
                    OnPropertyChanged(nameof(NewCommentText));
                }
            }
        }
        private ForumDTO _currentForum;
        public ForumDTO CurrentForum
        {
            get => _currentForum;
            set
            {
                if (_currentForum != value)
                {
                    if (_currentForum != null)
                    {
                        _currentForum.PropertyChanged -= OnForumPropertyChanged;
                    }
                    _currentForum = value;
                    OnPropertyChanged(nameof(CurrentForum));
                    if (_currentForum != null)
                    {
                        _currentForum.PropertyChanged += OnForumPropertyChanged;
                    }
                }
            }
        }
        public bool IsCommentingEnabled => CurrentForum != null && !CurrentForum.IsClosed;
        private void OnForumPropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(Forum.IsClosed))
            {
                OnPropertyChanged(nameof(IsCommentingEnabled));
            }
        }

        public ICommand AddCommentCommand { get; }

        public OpenForumViewModel(User user, int forumId)
        {
            _forumModel = _forumService.GetById(forumId);
            CurrentForum = ForumDTO.FromModel(_forumModel, 1);
            Creator = _userRepository.GetById(user.Id);
            Creator.ProfilePhoto = _imageRepository.GetById(Creator.ProfilePhoto.Id);

            AddCommentCommand = new RelayCommand(_ => AddComment());
            LoadComments();
        }
        public void LoadComments()
        {
            var comments = _commentService.GetAll()
                                          .Where(c => c.Forum.Id == CurrentForum.Id)
                                          .ToList();
            var commentDTOs = _commentService.MapCommentsToDTOs(comments, CurrentForum.Location.Id);
            CurrentForum.Comments.RefreshWith(commentDTOs);
        }

        private void AddComment()
        {
            if (!string.IsNullOrWhiteSpace(NewCommentText))
            {
                var newComment = new Comment
                {
                    AuthorId = Creator.Id,
                    Forum = _forumModel,
                    Text = NewCommentText,
                    CreatedAt = DateTime.Now,
                    IsMarkedGuest = _commentService.HasGuestStayedAtLocation(Creator.Id, _forumModel.Location.Id)
                };
                _commentService.Add(newComment);

                var comments = _commentService.GetAll().Where(c => c.Forum.Id == CurrentForum.Id)
                                                       .ToList(); _forumModel.Comments.Add(newComment);
                _forumModel = _forumService.UpdateForumMarkedStatus(_forumModel, comments);
                CurrentForum.IsMarked = _forumModel.IsMarked;

                LoadComments();
                NewCommentText = string.Empty;
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
