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
                if (obj is CommentDTO comment)
                {
                    if (!comment.IsMarkedGuest && !comment.IsMarkedOwner)
                    {
                        _commentService.ReportComment(comment.FromDTO());
                        comment.ReportCount++;
                        comment.IsMarkedGuest = true; // ili logika za owner
                    }
                }
            });
            PostCommentCommand = new RelayCommand(obj =>
            {
                if (string.IsNullOrWhiteSpace(NewCommentText) || NewCommentText == "Unesite komentar")
                    return;
                var forum = _forumRepository.GetAll()
                    .FirstOrDefault(f => f.Location.Id == _forumLocationId);
                if (forum == null)
                {
                    MessageBox.Show("Ne postoji forum za ovu lokaciju.");
                    return;
                }
                var forumLocation = _locationRepository.GetFullLocationById(forum.Location.Id);

                if (forumLocation == null)
                {
                    MessageBox.Show("Forum nema definisanu lokaciju.");
                    return;
                }
                if (!_commentService.DoesOwnerHaveAccommodationAtLocation(_loggedInOwner, forumLocation))
                {
                    MessageBox.Show("Samo vlasnici sa smeštajem na ovoj lokaciji mogu ostaviti komentar.");
                    return;
                }
                var ownerComment = _commentService.CreateOwnerComment(
                    _loggedInOwner,
                    forum, 
                    NewCommentText
                );
                var dto = CommentDTO.FromModel(ownerComment);
                dto.CretorName = _loggedInOwner.Username;
                if (SelectedGuestComment != null)
                    dto.RepliedToGuestName = SelectedGuestComment.CretorName;
                OwnerComments.Add(dto);
                NewCommentText = "Unesite komentar";
                SelectedGuestComment = null;
                ReplyPrefix = string.Empty;
            });
        }
        private void LoadComments(int locationId)
        {
            var allComments = _commentService.GetAll();
            var forumComments = allComments.Where(c => c.Forum.Id == locationId).ToList();
            GuestComments.Clear();
            OwnerComments.Clear();
            foreach (var comment in forumComments)
            {
                var dto = CommentDTO.FromModel(comment);
                dto.IsSelected = false;

                if (dto.IsMarkedOwner)
                    OwnerComments.Add(dto);
                else
                    GuestComments.Add(dto);
            }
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
