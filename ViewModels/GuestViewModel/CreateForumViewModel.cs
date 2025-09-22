using BookingApp.DTO.GuestDTO;
using BookingApp.Model;
using BookingApp.Repository.GuestRepository;
using BookingApp.Repository;
using BookingApp.Utill;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using BookingApp.DTO.OwnerDTO;
using System.ComponentModel;
using BookingApp.Service.GuestService;
using BookingApp.Service.OwnerService;
using BookingApp.Model.GuestModel;
using BookingApp.Model.OwnerModel;
using System.Windows;
using BookingApp.Utill.OwnerUtill;

namespace BookingApp.ViewModels.GuestViewModel
{
    public class CreateForumViewModel : INotifyPropertyChanged
    {
        public ICommand CreateForumCommand { get; }

        private User _user;
        private readonly ForumRepository _forumRepository = new ForumRepository();
        private readonly CommentRepository _commentRepository = new CommentRepository();
        private readonly UserRepository _userRepository = new UserRepository();
        private readonly LocationRepository _locationRepository = new LocationRepository();
        public ObservableCollection<ForumDTO> OpenForums { get; set; } = new ObservableCollection<ForumDTO>();
        private readonly ObservableCollection<ForumDTO> _allForums = new ObservableCollection<ForumDTO>();

        private ForumDTO _newForum;
        public ForumDTO NewForum
        {
            get => _newForum;
            set
            {
                _newForum = value;
                OnPropertyChanged(nameof(NewForum));
                if (_newForum != null)
                    _newForum.PropertyChanged += (s, e) => RaiseCanExecuteChanged();
            }
        }
        private string _statusMessage;
        public string StatusMessage
        {
            get => _statusMessage;
            set
            {
                if (_statusMessage != value)
                {
                    _statusMessage = value;
                    OnPropertyChanged(nameof(StatusMessage));
                }
            }
        }
        public ICommand OpenForumCommand { get; }
        public ICommand AddCommentCommand => new RelayCommand<object>(_ => AddComment());

        public CreateForumViewModel(User user)
        {
            _user = user;
            NewForum = new ForumDTO();
            OpenForums = new ObservableCollection<ForumDTO>();
            _allForums = new ObservableCollection<ForumDTO>();
            NewForum = new ForumDTO();
            NewForum.Creator = user;
            OpenForumCommand = new RelayCommand(_ => Submit(), _ => CanOpenForum());

            LoadForums();
        }
        private Comment AddComment()
        {
            var newComment = new Comment
            {
                GuestId = _user.Id, 
                ForumId = NewForum.Id,
                Text = NewForum.Comment,
                CreatedAt = DateTime.Now
            };

            _commentRepository.Add(newComment);

            return newComment;
            //LoadForums(); - posle da osvezimo forume

        }
        public void LoadForums()
        {
            OpenForums.Clear();
            var forums = _forumRepository.GetAll();
            var comments = _commentRepository.GetAll().ToList();

            foreach (var forum in forums)
            {
                var replyCount = comments.Count(c => c.ForumId == forum.Id);
                OpenForums.Add(ForumDTO.FromModel(forum, replyCount));

            }
        }
        private bool CanOpenForum()
        {
            return !string.IsNullOrWhiteSpace(NewForum.Location.City)
                && !string.IsNullOrWhiteSpace(NewForum.Location.Country)
                && !string.IsNullOrWhiteSpace(NewForum.Comment);
        }

        private void RaiseCanExecuteChanged()
        {
          //  (OpenForumCommand as RelayCommand)?.RaiseCanExecuteChanged();
        }
        private void Submit()
        {
            if (string.IsNullOrEmpty(NewForum.Location.City) || string.IsNullOrEmpty(NewForum.Comment))
            {
                return;
            }

            var existingLocation = _locationRepository.GetAll()
                                                      .FirstOrDefault(l => l.City == NewForum.Location.City && l.Country == NewForum.Location.Country);

            if (existingLocation == null)
            {
                var newLocation = LocationDTO.FromDTO(NewForum.Location);
                _locationRepository.Save(newLocation);
                NewForum.Location = LocationDTO.FromModel(newLocation);
            }
            else
            {
                NewForum.Location = LocationDTO.FromModel(existingLocation);
            }

            var forumToSave = NewForum.FromDTO();
            forumToSave.CreatedAt = DateTime.Now; 

            _forumRepository.Add(forumToSave);

            NewForum.Id = forumToSave.Id;
            forumToSave.Comments.Add(AddComment());
            _forumRepository.Update(forumToSave);


            StatusMessage = "Forum created successfully ✔";
            LoadForums();
            // ResetForm();
        }

        public void ResetForm()
        {
            NewForum.Location.City = "";
            NewForum.Location.Country = "";
            NewForum.Comment = "";
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

    }
}
