using BookingApp.DTO.GuestDTO;
using BookingApp.Model;
using BookingApp.Repository;
using BookingApp.Utill.GuestUtill;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using System.ComponentModel;
using BookingApp.Service.GuestService;
using System.Collections.Generic;
using BookingApp.DTO.OwnerDTO;

namespace BookingApp.ViewModels.GuestViewModel
{
    public class CreateForumViewModel : INotifyPropertyChanged
    {
        private readonly User _currentUser;
        private readonly ForumService _forumService = new ForumService();
        private readonly LocationRepository _locationRepository = new LocationRepository();
        private const string ForumCreatedMessage = "Forum created successfully ✔";
        public ObservableCollection<LocationDTO> Locations { get; } = new ObservableCollection<LocationDTO>();
        public ObservableCollection<ForumDTO> OpenForums { get; } = new ObservableCollection<ForumDTO>();
        private List<ForumDTO> _allForums = new List<ForumDTO>();
        private ForumDTO _newForum = new ForumDTO();
        public ForumDTO NewForum
        {
            get => _newForum;
            set { _newForum = value; OnPropertyChanged(nameof(NewForum)); }
        }
        private string _statusMessage;
        public string StatusMessage
        {
            get => _statusMessage;
            set { if (_statusMessage != value) { _statusMessage = value; OnPropertyChanged(nameof(StatusMessage)); } }
        }
        private string _forumSearchText;
        public string ForumSearchText
        {
            get => _forumSearchText;
            set
            {
                if (_forumSearchText != value)
                {
                    _forumSearchText = value;
                    OnPropertyChanged(nameof(ForumSearchText));
                    ApplyForumSearchFilter();
                }
            }
        }
        public ICommand CreateForumCommand { get; }
        public CreateForumViewModel(User user)
        {
            _currentUser = user;
            InitializeNewForum();
            CreateForumCommand = new RelayCommand(_ => SubmitForum(), _ => CanSubmitForum());

            LoadAvailableLocations();
            LoadForums();
        }
        private void LoadAvailableLocations()
        {
            var allLocations = _locationRepository.GetAll().Select(LocationDTO.FromModel);
            var usedLocationIds = _forumService.GetAll().Select(f => f.Location.Id).ToHashSet();

            var availableLocations = allLocations.Where(location => !usedLocationIds.Contains(location.Id)).ToList();
            Locations.RefreshWith(availableLocations);

            if (availableLocations.Any())
                NewForum.Location = availableLocations.First();
        }
        private void LoadForums()
        {
            _allForums = _forumService.GetOpenForumsWithCommentCounts()
                .Select(tuple => ForumDTO.FromModel(tuple.forum, tuple.commentCount))
                .OrderByDescending(f => f.CreateAt)
                .ToList();

            ApplyForumSearchFilter();
        }
        private bool CanSubmitForum()
        {
            return NewForum.Location != null &&
                   !string.IsNullOrWhiteSpace(NewForum.Comment.Text);
        }
        private void SubmitForum()
        {
            if (!CanSubmitForum()) return;
            var createdForum = _forumService.CreateForumWithComment(
                _currentUser,
                LocationDTO.FromDTO(NewForum.Location),
                NewForum.Comment.Text);

            NewForum.Id = createdForum.Id;
            StatusMessage = ForumCreatedMessage;
            LoadForums();
            LoadAvailableLocations();
            ResetNewForumForm();
        }
        private void ApplyForumSearchFilter()
        {
            OpenForums.Clear();
            var filteredForums = _forumService.FilterForumsBySearchText(_allForums, ForumSearchText);
            foreach (var forum in filteredForums)
                OpenForums.Add(forum);
        }
        private void ResetNewForumForm()
        {
            InitializeNewForum();
            if (Locations.Any())
                NewForum.Location = Locations.First();
        }
        private void InitializeNewForum()
        {
            NewForum = new ForumDTO
            {
                Creator = _currentUser,
                Comment = new CommentDTO()
            };
        }
        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged(string propertyName)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
