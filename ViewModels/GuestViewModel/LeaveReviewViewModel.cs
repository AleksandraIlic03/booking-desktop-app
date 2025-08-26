using BookingApp.DTO.GuestDTO;
using BookingApp.Model.GuestModel;
using BookingApp.Model.OwnerModel;
using BookingApp.Utill;
using BookingApp.Repository.GuestRepository;
using BookingApp.Repository.OwnerRepository;
using BookingApp.Service.GuestService;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using BookingApp.Model;
using BookingApp.View;

namespace BookingApp.ViewModels
{
    public class LeaveReviewViewModel : INotifyPropertyChanged
    {
        private readonly OwnerReviewService _ownerReviewService;
        private readonly ReservationService _reservationService;

        private readonly AccommodationRepository _accommodationRepository;
        private readonly ImageRepository _imageRepository;

        private int _reservationId;
        private Reservation _reservation;
        private int _hostBehaviorRating = 0;
        private int _cleanlinessRating = 0;
        private string _comment = "";

        public string CleanlinessStarsDisplay => GenerateStars(CleanlinessRating);
        public string HostBehaviorStarsDisplay => GetStarsString(HostBehaviorRating);

        public List<int> StarPositions => new List<int> { 1, 2, 3, 4, 5 };


        private string GenerateStars(int rating)
        {
            return new string('★', rating) + new string('☆', 5 - rating);
        }

        public ObservableCollection<Model.OwnerModel.Image> SelectedImages { get; set; } = new ObservableCollection<Model.OwnerModel.Image>();
        public ObservableCollection<Model.OwnerModel.Image> ImagePaths { get; set; } = new ObservableCollection<Model.OwnerModel.Image>();

        public Accommodation SelectedAccommodation { get; set; }
        public Reservation SelectedReservation { get; set; }

        public event PropertyChangedEventHandler PropertyChanged;

        private readonly User _user;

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

        private string _statusMessageColor = "Black"; // default
        public string StatusMessageColor
        {
            get => _statusMessageColor;
            set
            {
                if (_statusMessageColor != value)
                {
                    _statusMessageColor = value;
                    OnPropertyChanged(nameof(StatusMessageColor));
                }
            }
        }

        public LeaveReviewViewModel(User user, int reservationId)
        {
            _reservationId = reservationId;

            _reservationService = new ReservationService();
            _ownerReviewService = new OwnerReviewService();

            _accommodationRepository = new AccommodationRepository();
            _imageRepository = new ImageRepository();

            _user = user;

            SetCleanlinessRatingCommand = new RelayCommand<object>(param =>
            {
                if (int.TryParse(param?.ToString(), out int rating))
                {
                    CleanlinessRating = rating;
                }
            });

            SetHostBehaviorRatingCommand = new RelayCommand<object>(param =>
            {
                if (int.TryParse(param?.ToString(), out int rating))
                {
                    HostBehaviorRating = rating;
                }
            });




            LoadData();
        }

        private void LoadData()
        {
            SelectedReservation = _reservationService.GetReservationById(_reservationId);

            SelectedAccommodation = _accommodationRepository.GetById(SelectedReservation.AccommodationId);
            SelectedAccommodation.Images = _imageRepository.GetByAccommodationId(SelectedAccommodation.Id);
            SelectedAccommodation.CurrentImageIndex = 0;

            OnPropertyChanged(nameof(SelectedAccommodation));
            OnPropertyChanged(nameof(SelectedReservation));
            OnPropertyChanged(nameof(ReservationDateRange));
        }

        public string ReservationDateRange
        {
            get
            {
                if (SelectedReservation == null) return string.Empty;
                return $"{SelectedReservation.StartDate:dd.MM.yyyy} - {SelectedReservation.EndDate:dd.MM.yyyy}";
            }
        }

        public int CleanlinessRating
        {
            get => _cleanlinessRating;
            set
            {
                if (_cleanlinessRating != value)
                {
                    _cleanlinessRating = value;
                    OnPropertyChanged(nameof(CleanlinessRating));
                    OnPropertyChanged(nameof(CleanlinessStarsDisplay));
                    OnPropertyChanged(nameof(CleanlinessStars));
                }
            }
        }

        public int HostBehaviorRating
        {
            get => _hostBehaviorRating;
            set
            {
                if (_hostBehaviorRating != value)
                {
                    _hostBehaviorRating = value;
                    OnPropertyChanged(nameof(HostBehaviorRating));
                    OnPropertyChanged(nameof(HostBehaviorStarsDisplay));
                    OnPropertyChanged(nameof(HostBehaviorStars));
                }
            }
        }


        public string Comment
        {
            get => _comment;
            set
            {
                if (_comment != value)
                {
                    _comment = value;
                    OnPropertyChanged(nameof(Comment));
                }
            }
        }

        public ICommand SubmitReviewCommand => new RelayCommand<object>(_ => SubmitReview());
        public ICommand CancelCommand => new RelayCommand<object>(_ => ResetForm());
        public ICommand SelectImagesCommand => new RelayCommand<object>(_ => SelectImages());
        public ICommand SetCleanlinessRatingCommand { get; }
        public ICommand SetHostBehaviorRatingCommand { get; }

        public List<string> CleanlinessStars
        {
            get
            {
                var stars = new List<string>();
                for (int i = 1; i <= 5; i++)
                    stars.Add(i <= CleanlinessRating ? "★" : "☆");
                return stars;
            }
        }

        public List<string> HostBehaviorStars
        {
            get
            {
                var stars = new List<string>();
                for (int i = 1; i <= 5; i++)
                    stars.Add(i <= HostBehaviorRating ? "★" : "☆");
                return stars;
            }
        }
        private void SubmitReview()
        {
            if (CleanlinessRating == 0 || HostBehaviorRating == 0)
            {
                ShowError("Plase rate a Cleanliness and HostBehavior");
                return;
            }

            foreach (var image in SelectedImages)
            {
                _imageRepository.Save(image);
            }


            var reviewDTO = new OwnerReviewDTO
            {
                ReservationId = _reservationId,
                OwnerBehavior = HostBehaviorRating,
                Cleanliness = CleanlinessRating,
                Comment = Comment,
                Images = new List<Model.OwnerModel.Image>(ImagePaths),
                ReviewDate = DateTime.Now,
                GuestId = _user.Id,
                OwnerId = SelectedAccommodation.OwnerId

            };

            try
            {
                _ownerReviewService.AddRating(reviewDTO);
                ShowSuccess("Review submitted successfully ✔");
                ResetForm();

            }
            catch (Exception ex)
            {
                ShowError("Failed");
            }
        }

        private void ShowError(string message)
        {
            StatusMessage = message;
            StatusMessageColor = "DarkRed";
        }

        private void ShowSuccess(string message)
        {
            StatusMessage = message;
            StatusMessageColor = "DarkOliveGreen";
        }

        private string GetStarsString(int rating)
        {
            return new string('★', rating) + new string('☆', 5 - rating);
        }


        public void ResetForm()
        {
            CleanlinessRating = 0;
            HostBehaviorRating = 0;
            Comment = "";
            ImagePaths.Clear();
            SelectedImages.Clear();

            OnPropertyChanged(nameof(CleanlinessRating));
            OnPropertyChanged(nameof(HostBehaviorRating));
            OnPropertyChanged(nameof(Comment));
        }

        private void SelectImages()
        {
            var dialog = new OpenFileDialog
            {
                Filter = "Image Files (*.png;*.jpg;*.jpeg)|*.png;*.jpg;*.jpeg",
                Multiselect = true
            };

            if (dialog.ShowDialog() == true)
            {
                foreach (string file in dialog.FileNames)
                {
                    string fileName = System.IO.Path.GetFileName(file);
                    string destDirectory = "../../../Resources/Images/";
                    string destPath = System.IO.Path.Combine(destDirectory, fileName);

                    int counter = 1;
                    while (System.IO.File.Exists(destPath))
                    {
                        string nameWithoutExt = System.IO.Path.GetFileNameWithoutExtension(fileName);
                        string ext = System.IO.Path.GetExtension(fileName);
                        destPath = System.IO.Path.Combine(destDirectory, $"{nameWithoutExt}_{counter}{ext}");
                        counter++;
                    }

                    System.IO.File.Copy(file, destPath, overwrite: false);

                    Model.OwnerModel.Image newImage = new Model.OwnerModel.Image
                    {
                        Path = destPath.Replace("../../../", "") // relativna putanja
                    };

                    ImagePaths.Add(newImage);
                    SelectedImages.Add(newImage);
                }
            }
        }



        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
