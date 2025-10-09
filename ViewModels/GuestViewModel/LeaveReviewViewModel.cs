using BookingApp.DTO.GuestDTO;
using BookingApp.DTO.OwnerDTO;
using BookingApp.Utill;
using BookingApp.Service.GuestService;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Input;
using BookingApp.Service.OwnerService;
using BookingApp.Service.GuestService.Helper;

namespace BookingApp.ViewModels
{
    public class LeaveReviewViewModel : INotifyPropertyChanged
    {
        private readonly OwnerReviewService _ownerReviewService = new OwnerReviewService();
        private readonly ReservationService _reservationService = new ReservationService();
        private readonly AccommodationImageService _imageService = new AccommodationImageService();
        private readonly ImageHandlerService _imageHandler = new ImageHandlerService();
        private readonly List<string> _tempImagePaths = new List<string>();
        private OwnerReviewDTO _ownerReviewDTO;
        private string _statusMessage;
        public OwnerReviewDTO SelectedReview
        {
            get => _ownerReviewDTO;
            set { _ownerReviewDTO = value; OnPropertyChanged(nameof(SelectedReview)); }
        }
        public string StatusMessage
        {
            get => _statusMessage;
            set { _statusMessage = value; OnPropertyChanged(nameof(StatusMessage)); }
        }
        public ObservableCollection<ImageDTO> SelectedImages { get; set; } = new ObservableCollection<ImageDTO>();
        public ObservableCollection<ImageDTO> ImagePaths { get; set; } = new ObservableCollection<ImageDTO>();
        public AccommodationReservationDTO SelectedReservation { get; set; } = new AccommodationReservationDTO();
        public ObservableCollection<GuestReviewDTO> PendingReviews { get; private set; } = new();

        private readonly Model.User _user;
        public event PropertyChangedEventHandler PropertyChanged;
        public LeaveReviewViewModel(Model.User user, int reservationId)
        {
            SelectedReview = new OwnerReviewDTO();
            SelectedReview.GuestId = user.Id;
            _user = user;

            SetCleanlinessRatingCommand = new RelayCommand<object>(p =>
            {
                SetRating(p, rating => SelectedReview.CleanlinessRating = rating);
            });
            SetHostBehaviorRatingCommand = new RelayCommand<object>(p =>
            {
                SetRating(p, rating => SelectedReview.HostBehaviorRating = rating);
            });
            LoadData(reservationId);
            LoadReviews();
        }
        private void SetRating(object parameter, Action<int> setAction)
        {
            int rating = int.TryParse(parameter?.ToString(), out var r) ? r : 0;
            setAction(rating);
            SelectedReview = SelectedReview;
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
        public ICommand SubmitReviewCommand => new RelayCommand<object>(_ => SubmitReview());
        public ICommand CancelCommand => new RelayCommand<object>(_ => CancelReview());
        public ICommand SelectImagesCommand => new RelayCommand<object>(_ => SelectImages());
        public ICommand SetCleanlinessRatingCommand { get; }
        public ICommand SetHostBehaviorRatingCommand { get; }
        public ICommand RemoveImageCommand => new RelayCommand<ImageDTO>(RemoveImage);
        private void SubmitReview()
        {
            if (!ValidationHelper.ValidateReview(SelectedReview, out string errorMessage))
            {
                StatusMessage = errorMessage;
                return;
            }
            SelectedReview.Images = new List<ImageDTO>(ImagePaths);
            try
            {
                _ownerReviewService.AddRating(SelectedReview);
                StatusMessage = "Review submitted successfully ✔";
                LoadReviews();
                ResetForm();
            }
            catch (Exception)
            {
                StatusMessage = "Already submitted review";
            }
        }
        private void RemoveImage(ImageDTO imageToRemove)
        {
            _imageHandler.RemoveImage(imageToRemove, ImagePaths, SelectedImages);
        }
        public void LoadReviews()
        {
            PendingReviews.Clear();
            var completedReservations = _reservationService.GetCompletedGuestReservations(_user.Id);
            var (pending, _) = _ownerReviewService.LoadReviewsForGuest(_user.Id, completedReservations);
            foreach (var review in pending)
                PendingReviews.Add(review);
        }
        public void ResetForm()
        {
            SelectedReview.CleanlinessRating = SelectedReview.HostBehaviorRating = 0;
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
        private void SelectImages()
        {
            var newImages = _imageHandler.SelectAndSaveImages();
            foreach (var img in newImages)
            {
                ImagePaths.Add(img);
                SelectedImages.Add(img);
            }
            SelectedReview.Images = new List<ImageDTO>(ImagePaths);
        }
        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
