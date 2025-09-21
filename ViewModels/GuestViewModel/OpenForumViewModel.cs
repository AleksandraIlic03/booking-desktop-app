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

namespace BookingApp.ViewModels.GuestViewModel
{
    public class OpenForumViewModel : INotifyPropertyChanged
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
            }
        }
        public ICommand OpenForumCommand => new RelayCommand<object>(_ => Submit());
        public ICommand AddCommentCommand => new RelayCommand<object>(_ => AddComment());

        public OpenForumViewModel(User user)
        {
            _user = user;
            NewForum = new ForumDTO();
            OpenForums = new ObservableCollection<ForumDTO>();
            _allForums = new ObservableCollection<ForumDTO>();
            NewForum = new ForumDTO();
            NewForum.Creator = user;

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
                // If it exists, use the existing one.
                NewForum.Location = LocationDTO.FromModel(existingLocation);
            }


            // Set the Location on the DTO BEFORE converting to a model

            // Now, convert the DTO to a model. The correct Location.Id will be used.
            var forumToSave = NewForum.FromDTO();
            forumToSave.CreatedAt = DateTime.Now; // Set creation date in the model

            // Save the forum first to get an ID for the comment
            _forumRepository.Add(forumToSave);

            // Assign the newly created forum's ID to the DTO for the comment
            NewForum.Id = forumToSave.Id;
            forumToSave.Comments.Add(AddComment());
            _forumRepository.Update(forumToSave);


            MessageBox.Show("Forum created successfully!");
            // You may also want to refresh the view or clear the form
            // ResetForm();
        }


        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

    }
}
