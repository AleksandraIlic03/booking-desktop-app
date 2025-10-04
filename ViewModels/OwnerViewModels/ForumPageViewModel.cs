using BookingApp.Service.GuestService;
using BookingApp.DTO.GuestDTO;
using BookingApp.Model;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Input;
using System.Linq;
using BookingApp.Model.GuestModel;
using BookingApp.Repository.OwnerRepository;
using System.Windows;
using BookingApp.Repository;
using BookingApp.Repository.GuestRepository;
using System;
using BookingApp.Service.OwnerService;
namespace BookingApp.ViewModels
{
    public class ForumPageViewModel : INotifyPropertyChanged
    {
        private readonly CommentService _commentService = new CommentService();
        private readonly User _loggedInOwner;
        public ObservableCollection<CommentDTO> GuestComments { get; set; } = new ObservableCollection<CommentDTO>();
        public ObservableCollection<CommentDTO> OwnerComments { get; set; } = new ObservableCollection<CommentDTO>();
        public ICommand ReportCommentCommand { get; set; }
        public ICommand PostCommentCommand { get; set; }
        public ICommand SelectGuestCommentCommand { get; set; }

        private CommentDTO _selectedGuestComment;
        public CommentDTO SelectedGuestComment
        {
            get => _selectedGuestComment;
            set { _selectedGuestComment = value; OnPropertyChanged(nameof(SelectedGuestComment)); }
        }
        private string _newCommentText = "Unesite komentar";
        public string NewCommentText
        {
            get => _newCommentText;
            set { _newCommentText = value; OnPropertyChanged(nameof(NewCommentText)); }
        }
        private string _replyPrefix;
        public string ReplyPrefix
        {
            get => _replyPrefix;
            set { _replyPrefix = value; OnPropertyChanged(nameof(ReplyPrefix)); }
        }
        private readonly AccommodationRepository _accommodationRepository = new AccommodationRepository();
        private readonly LocationRepository _locationRepository = new LocationRepository();
        private readonly int _forumLocationId;
        private readonly ForumRepository _forumRepository = new ForumRepository();
        private readonly OwnerForumService _ownerForumService = new OwnerForumService();
        private readonly OwnerCommentService _ownerCommentService = new OwnerCommentService();
        public ForumPageViewModel(int locationId, User loggedInOwner)
        {
            _loggedInOwner = loggedInOwner;
            _forumLocationId = locationId;
            LoadComments(locationId);

            SelectGuestCommentCommand = new RelayCommand(obj =>
            {
                if (obj is CommentDTO comment)
                    SelectGuestComment(comment);
            });
            ReportCommentCommand = new RelayCommand(obj =>
            {
                if (obj is CommentDTO commentToReport)
                {
                    var result = _ownerCommentService.ReportComment(commentToReport, _loggedInOwner, _forumLocationId);
                    if (!result.success && result.message != null)
                        MessageBox.Show(result.message);
                }
            });
            PostCommentCommand = new RelayCommand(obj =>
            {
                var result = _ownerCommentService.PostOwnerComment(_loggedInOwner, NewCommentText, SelectedGuestComment, _forumLocationId);
                if (!result.success && result.message != null)
                {
                    MessageBox.Show(result.message);
                    return;
                }

                if (result.newComment != null)
                    OwnerComments.Add(result.newComment);

                NewCommentText = "Unesite komentar";
                SelectedGuestComment = null;
                ReplyPrefix = string.Empty;
            });
        }
        private void LoadComments(int locationId)
        {
            var (guestComments, ownerComments) = _ownerForumService.LoadComments(locationId);
            GuestComments.Clear();
            OwnerComments.Clear();
            foreach (var g in guestComments) GuestComments.Add(g);
            foreach (var o in ownerComments) OwnerComments.Add(o);
        }
        public void SelectGuestComment(CommentDTO comment)
        {
            foreach (var c in GuestComments) c.IsSelected = false;
            comment.IsSelected = true;
            SelectedGuestComment = comment;
            ReplyPrefix = $"Odgovor korisniku {comment.CretorName}: ";
        }
        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string prop) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
    }
}
