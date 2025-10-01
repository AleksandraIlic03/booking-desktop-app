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
using BookingApp.Repository.OwnerRepository;
using OxyPlot;
using BookingApp.View;
using BookingApp.Model;
using Microsoft.VisualBasic.ApplicationServices;
using User = BookingApp.Model.User;

namespace BookingApp.ViewModels.GuestViewModel
{
    public class OpenForumViewModel : INotifyPropertyChanged
    {

        public ObservableCollection<CommentDTO> Comments { get; set; } = new ObservableCollection<CommentDTO>();
        public ObservableCollection<CommentDTO> Comments0 { get; set; } // 0

        private User _creator;
        public User Creator
        {
            get => _creator;
            set
            {
                _creator = value;
                OnPropertyChanged(nameof(Creator));
            }
        }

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
                    //((RelayCommand)AddCommentCommand).RaiseCanExecuteChanged();
                    ((RelayCommand<object>)AddCommentCommand).RaiseCanExecuteChanged();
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
        

        private readonly ForumRepository _forumRepository = new ForumRepository();
        private readonly CommentRepository _commentRepository = new CommentRepository();
        private readonly ImageRepository _imageRepository = new ImageRepository();
        private readonly LocationRepository _locationRepository = new LocationRepository();
        private readonly ChartService _chartService = new ChartService();
        public ObservableCollection<ForumDTO> OpenForums { get; set; } = new ObservableCollection<ForumDTO>();
        public bool IsCommentingEnabled => CurrentForum != null && !CurrentForum.IsClosed;

        private void OnForumPropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(Forum.IsClosed))
            {
                OnPropertyChanged(nameof(IsCommentingEnabled));
                //((RelayCommand)AddCommentCommand).RaiseCanExecuteChanged();
                ((RelayCommand<object>)AddCommentCommand).RaiseCanExecuteChanged();
            }
        }

        public ICommand AddCommentCommand { get; }

        public OpenForumViewModel(User user, int forumId)
        {
            var curr = _forumRepository.GetById(forumId);
            CurrentForum = ForumDTO.FromModel(curr, 1);
            //MessageBox.Show(CurrentForum.Id.ToString());
            var loc = _locationRepository.GetById(curr.LocationId);
            CurrentForum.Location = LocationDTO.FromModel(loc);
            Creator = user;
            Creator.ProfilePhoto = _imageRepository.GetById(10) ?? new Image();

            Comments0 = new ObservableCollection<CommentDTO>
            {
                new CommentDTO
                {
                    Id = 1,
                    ForumId = 2,
                    Cretor = new User
                    {
                        Id = 4,
                        Username = "Pera",
                        ProfilePhoto = new Image { Id = 10 }
                    },
                    Text = "Odlično mesto za posetu, preporučujem svima!",
                    CreatedAt = new DateTime(2025, 3, 12),
                    IsMarked = false,
                    IsOwner = false
                },
                new CommentDTO
                {
                    Id = 2,
                    ForumId = 2,
                    Cretor = new User
                    {
                        Id = 4,
                        Username = "Marija",
                        ProfilePhoto = new Image { Id = 10 }
                    },
                    Text = "Sjajno za porodični odmor.",
                    CreatedAt = new DateTime(2025, 3, 14),
                    IsMarked = true,
                    IsOwner = false
                },
                new CommentDTO
                {
                    Id = 3,
                    ForumId = 2,
                    Cretor = new User
                    {
                        Id = 4,
                        Username = "Sara",
                        ProfilePhoto = new Image { Id = 10 }
                    },
                    Text = "Gosti često hvale blizinu restorana i supermarketa, sve je na dohvat ruke.",
                    CreatedAt = new DateTime(2025, 3, 20),
                    IsMarked = false,
                    IsOwner = true
                },
                new CommentDTO
                {
                    Id = 4,
                    ForumId = 2,
                    Cretor = new User
                    {
                        Id = 4,
                        Username = "Pera",
                        ProfilePhoto = new Image { Id = 10 }
                    },
                    Text = "Savršeno mesto za miran odmor, a opet dovoljno blizu kafića i trgovina.",
                    CreatedAt = new DateTime(2025, 3, 12),
                    IsMarked = false,
                    IsOwner = false
                },
                new CommentDTO
                {
                    Id = 5,
                    ForumId = 2,
                    Cretor = new User
                    {
                        Id = 4,
                        Username = "Ivan",
                        ProfilePhoto = new Image { Id = 10 }
                    },
                    Text = "Jako prijatno za porodice, parkovi i dečje atrakcije su veoma blizu.",
                    CreatedAt = new DateTime(2025, 3, 12),
                    IsMarked = false,
                    IsOwner = false
                },
                new CommentDTO
                {
                    Id = 6,
                    ForumId = 2,
                    Cretor = new User
                    {
                        Id = 4,
                        Username = "Sara",
                        ProfilePhoto = new Image { Id = 10 }
                    },
                    Text = "Ponosni smo na našu lokaciju koja nudi sve što je potrebno za udoban boravak.",
                    CreatedAt = new DateTime(2025, 3, 12),
                    IsMarked = false,
                    IsOwner = true
                },
                new CommentDTO
                {
                    Id = 7,
                    ForumId = 2,
                    Cretor = new User
                    {
                        Id = 4,
                        Username = "Pera",
                        ProfilePhoto = new Image { Id = 10 } 
                    },
                    Text = "Da li neko može da preporuči restoran u blizini",
                    CreatedAt = new DateTime(2025, 3, 12),
                    IsMarked = false,
                    IsOwner = false
                }
            };
            LoadProfilePhoto();
            //AddCommentCommand = new RelayCommand(_ => AddComment());
            AddCommentCommand = new RelayCommand<object>(_ => AddComment(), _ => IsCommentingEnabled && !string.IsNullOrWhiteSpace(NewCommentText));

        }

        private void AddComment()
        {
            //MessageBox.Show("NewCommentText: '" + NewCommentText + "'");

            if (!string.IsNullOrWhiteSpace(NewCommentText))
            {
                var newComment = new CommentDTO
                {
                    Text = NewCommentText,
                    CreatedAt = DateTime.Now,
                    IsMarked = false,
                    Cretor = Creator,
                    IsOwner = false
                };

                Comments.Add(newComment);
                NewCommentText = string.Empty; 
            }
        }

        public void LoadProfilePhoto()
        {
            foreach (var commentDTO in Comments0)
            {
                commentDTO.Cretor.ProfilePhoto = _imageRepository.GetById(commentDTO.Cretor.ProfilePhoto.Id);
                Comments.Add(commentDTO);
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

    }
}
