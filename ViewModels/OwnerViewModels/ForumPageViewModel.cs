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
                if (obj is CommentDTO commentToReport)
                {
                    var originalComment = _commentService.GetById(commentToReport.Id);
                    if (originalComment == null) return;

                    if (originalComment.ReportedByOwnerIds != null && originalComment.ReportedByOwnerIds.Contains(_loggedInOwner.Id))
                    {
                        MessageBox.Show("Već ste prijavili ovaj komentar.");
                        return;
                    }

                    if (originalComment.IsMarkedOwner)
                    {
                        MessageBox.Show("Ne možete prijaviti komentar vlasnika.");
                        return;
                    }
                    bool guestWasHere = HasGuestVisitedLocation(originalComment.AuthorId, _forumLocationId);

                    if (guestWasHere)
                    {
                        MessageBox.Show("Gost je zaista boravio na ovoj lokaciji – komentar se ne može prijaviti.");
                        return;
                    }

                    _commentService.ReportComment(originalComment, _loggedInOwner.Id);
                    commentToReport.ReportCount++;
                    MessageBox.Show($"Komentar korisnika {commentToReport.CretorName} je prijavljen. Trenutno prijava: {commentToReport.ReportCount}.");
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
        private bool HasGuestVisitedLocation(int guestId, int locationId)
        {
            var reservationsRepo = new ReservationRepository();
            var accommodationsRepo = new AccommodationRepository();
            var guestReservations = reservationsRepo.GetAll()
                .Where(r => r.GuestId == guestId)
                .ToList();
            var forum = _forumRepository.GetAll().FirstOrDefault(f => f.Location.Id == locationId);
            if (forum == null) return false;
            var forumLocation = _locationRepository.GetFullLocationById(forum.Location.Id);
            if (forumLocation == null) return false;
            foreach (var r in guestReservations)
            {
                var acc = accommodationsRepo.GetById(r.AccommodationId);

                if (acc == null)
                {
                    Console.WriteLine($"Upozorenje: Rezervacija {r.Id} referencira nepostojeći smeštaj ({r.AccommodationId})");
                    continue;
                }

                if (acc.Location == null)
                {
                    Console.WriteLine($"Upozorenje: Smeštaj {acc.Id} ({acc.Name}) nema postavljenu lokaciju!");
                    continue;
                }

                if (acc.Location.Id == forumLocation.Id)
                {
                    return true; 
                }
            }

            return false;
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

                if (!dto.IsMarkedOwner)
                {
                    bool guestWasHere = HasGuestVisitedLocation(comment.AuthorId, locationId);

                    if (!guestWasHere)
                    {
                        dto.NotVisited = "Nije bio na lokaciji!";
                    }

                    GuestComments.Add(dto);
                }
                else
                {
                    OwnerComments.Add(dto);
                }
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
