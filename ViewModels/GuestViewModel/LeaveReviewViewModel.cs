using BookingApp.DTO.GuestDTO;
using BookingApp.DTO.OwnerDTO;
using BookingApp.Utill;
using BookingApp.Service.GuestService;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Input;
using BookingApp.Model;
using BookingApp.Service.OwnerService;
using BookingApp.Model.GuestModel;
using BookingApp.Model.OwnerModel;
using System.Linq;
using Microsoft.VisualBasic.ApplicationServices;
using System.Windows;
using System.Reflection.PortableExecutable;

namespace BookingApp.ViewModels
{
    public class LeaveReviewViewModel : INotifyPropertyChanged
    {
        private readonly AccommodationService _accommodationService = new AccommodationService();
        private readonly OwnerReviewService _ownerReviewService = new OwnerReviewService();
        private readonly ReservationService _reservationService = new ReservationService();
        private readonly AccommodationImageService _imageService = new AccommodationImageService();
        private readonly GuestRatingService _reviewService = new GuestRatingService();
        private readonly List<string> _tempImagePaths = new List<string>();


        private OwnerReviewDTO _ownerReviewDTO;
        public OwnerReviewDTO SelectedReview
        {
            get => _ownerReviewDTO;
            set
            {
                _ownerReviewDTO = value;
                OnPropertyChanged(nameof(SelectedReview));
            }
        }

        public ObservableCollection<ImageDTO> SelectedImages { get; set; } = new ObservableCollection<ImageDTO>();
        public ObservableCollection<ImageDTO> ImagePaths { get; set; } = new ObservableCollection<ImageDTO>();
        public AccommodationReservationDTO SelectedReservation { get; set; } = new AccommodationReservationDTO();
        public ObservableCollection<GuestReviewDTO> PendingReviews { get; private set; } = new();

        private readonly Model.User _user;
        public event PropertyChangedEventHandler PropertyChanged;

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

        public LeaveReviewViewModel(Model.User user, int reservationId)
        {
            SelectedReview = new OwnerReviewDTO();
            SelectedReview.GuestId = user.Id;
            _user = user;

            SetCleanlinessRatingCommand = new RelayCommand<object>(p =>
            {
                SelectedReview.CleanlinessRating = int.TryParse(p?.ToString(), out var r) ? r : 0;
                SelectedReview = SelectedReview;
            });

            SetHostBehaviorRatingCommand = new RelayCommand<object>(p =>
            {
                SelectedReview.HostBehaviorRating = int.TryParse(p?.ToString(), out var r) ? r : 0;
                SelectedReview = SelectedReview;
            });

            LoadData(reservationId);
            LoadReviews(reservationId);
        }

        private void LoadData(int reservationId)
        {
            var reservation = _reservationService.GetReservationById(reservationId);
            var accommodation = _reservationService.GetAccommodatioById(reservation.AccommodationId);

            SelectedReservation = AccommodationReservationDTO.From(reservation, accommodation);
            SelectedReview.ReservationId = reservationId;
            SelectedReview.OwnerId = accommodation.OwnerId;
            SelectedReview.AccommodationId = accommodation.Id;
        }

        public string ReservationDateRange =>
            SelectedReservation == null ? string.Empty :
            $"{SelectedReservation.StartDate:dd.MM.yyyy} - {SelectedReservation.EndDate:dd.MM.yyyy}";

        public ICommand SubmitReviewCommand => new RelayCommand<object>(_ => SubmitReview());
        public ICommand CancelCommand => new RelayCommand<object>(_ => CancelReview());
        public ICommand SelectImagesCommand => new RelayCommand<object>(_ => SelectImages());
        public ICommand SetCleanlinessRatingCommand { get; }
        public ICommand SetHostBehaviorRatingCommand { get; }
        public ICommand RemoveImageCommand => new RelayCommand<ImageDTO>(RemoveImage);

        private void SubmitReview()
        {
            if (SelectedReview.CleanlinessRating == 0 || SelectedReview.HostBehaviorRating == 0)
            {
                StatusMessage = "Please rate Cleanliness and HostBehavior";
                return;
            }

            SelectedReview.Images = new List<ImageDTO>(ImagePaths);

            try
            {
                _ownerReviewService.AddRating(SelectedReview);
                StatusMessage = "Review submitted successfully ✔";
            }
            catch (Exception)
            {
                StatusMessage = "Already submitted review";
            }

            ResetForm();
        }
        private void RemoveImage(ImageDTO imageToRemove)
        {
            if (imageToRemove == null) return;
            ImagePaths.Remove(imageToRemove);
            SelectedImages.Remove(imageToRemove);
            _imageService.DeleteImage(imageToRemove.Path);
        }

        public void LoadReviews(int resID)
        {
            PendingReviews.Clear();
            var accommodations = _accommodationService.GetAll().ToDictionary(a => a.Id);
            var reservations = _reservationService.GetAll()
                .Where(IsGuestReservation)
                .ToList();

            foreach (var reservation in reservations)
            {
                if (reservation.Id != resID)
                {
                    if (!accommodations.TryGetValue(reservation.AccommodationId, out var accommodation)) continue;
                    _accommodationService.LoadImages(accommodation);
                    var ownerReview = _ownerReviewService.GetAll()
                        .FirstOrDefault(gr => IsReviewByGuest(gr, reservation));
                    if (ownerReview == null)
                    {
                        if (_reviewService.IsPendingReview(reservation))
                        {
                            PendingReviews.Add(GuestReviewDTO.From(reservation, accommodation));
                        }
                    }
                }
            }
        }
        private bool IsGuestReservation(Reservation r) => r.GuestId == _user.Id && r.EndDate < DateTime.Now;
        private bool IsReviewByGuest(OwnerReview review, Reservation r) => review.ReservationId == r.Id && review.GuestId == _user.Id;

        public void ResetForm()
        {
            SelectedReview.CleanlinessRating = 0;
            SelectedReview.HostBehaviorRating = 0;
            SelectedReview.Comment = "";
            ImagePaths.Clear();
            SelectedImages.Clear();
            SelectedReview = SelectedReview;
        }

        private void CancelReview()
        {
            ResetForm();
            foreach (var path in _tempImagePaths)
            {
                _imageService.DeleteImage(path);
            }

            _tempImagePaths.Clear(); 
        }

        public void AddImageFromPath(string filePath)
        {
            // Provera da li slika već postoji u listi
            if (ImagePaths.Any(img => img.Path == filePath))
            {
                // Ako postoji, ne radimo ništa
                return;
            }

            try
            {
                var imageDTO = _imageService.SaveImage(filePath, 0);

                if (imageDTO != null)
                {
                    ImagePaths.Add(imageDTO);
                    SelectedImages.Add(imageDTO);

                    _tempImagePaths.Add(imageDTO.Path);
                }
            }
            catch (Exception ex)
            {
                StatusMessage = $"Greška pri dodavanju slike: {ex.Message}";
            }
        }
        private void SelectImages()
        {
            var dialog = new Microsoft.Win32.OpenFileDialog
            {
                Filter = "Image Files (*.png;*.jpg;*.jpeg)|*.png;*.jpg;*.jpeg",
                Multiselect = true
            };

            if (dialog.ShowDialog() != true) return;

            var imageDTOs = _imageService.SaveImages(dialog.FileNames);

            var newImages = imageDTOs.Select(dto => new ImageDTO
            {
                Id = dto.Id,
                Path = dto.Path
            }).ToList();

            foreach (var img in newImages)
            {
                ImagePaths.Add(img);
                SelectedImages.Add(img);
                _tempImagePaths.Add(img.Path);
            }

            SelectedReview.Images = new List<ImageDTO>(ImagePaths);
        }

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
