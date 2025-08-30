using BookingApp.DTO.GuestDTO;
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

namespace BookingApp.ViewModels
{
    public class LeaveReviewViewModel : INotifyPropertyChanged
    {
        private readonly OwnerReviewService _ownerReviewService = new OwnerReviewService();
        private readonly ReservationService _reservationService = new ReservationService();
        private readonly AccommodationImageService _imageService = new AccommodationImageService();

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
        public ObservableCollection<Model.OwnerModel.Image> SelectedImages { get; set; } = new ObservableCollection<Model.OwnerModel.Image>();
        public ObservableCollection<Model.OwnerModel.Image> ImagePaths { get; set; } = new ObservableCollection<Model.OwnerModel.Image>();
        public AccommodationReservationDTO SelectedReservation { get; set; }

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
        public LeaveReviewViewModel(User user, int reservationId)
        {
            SelectedReview = new OwnerReviewDTO();
            SelectedReview.GuestId = user.Id;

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
        }
        private void LoadData(int _reservationId)
        {
            var reservation = _reservationService.GetReservationById(_reservationId);
            var accommodation = _reservationService.GetAccommodatioById(reservation.AccommodationId);

            SelectedReservation = AccommodationReservationDTO.From(reservation, accommodation);
            SelectedReview.ReservationId = _reservationId;
            SelectedReview.OwnerId = accommodation.OwnerId;
        }
        public string ReservationDateRange =>
            SelectedReservation == null ? string.Empty :
            $"{SelectedReservation.StartDate:dd.MM.yyyy} - {SelectedReservation.EndDate:dd.MM.yyyy}";
        public ICommand SubmitReviewCommand => new RelayCommand<object>(_ => SubmitReview());
        public ICommand CancelCommand => new RelayCommand<object>(_ => ResetForm());
        public ICommand SelectImagesCommand => new RelayCommand<object>(_ => SelectImages());
        public ICommand SetCleanlinessRatingCommand { get; }
        public ICommand SetHostBehaviorRatingCommand { get; }
        private void SubmitReview()
        {
            if (SelectedReview.CleanlinessRating == 0 || SelectedReview.HostBehaviorRating == 0)
            {
                StatusMessage = "Plase rate a Cleanliness and HostBehavior";
                return;
            }
            SelectedReview.Images = new List<Model.OwnerModel.Image>(ImagePaths);
            try
            {
                _ownerReviewService.AddRating(SelectedReview);
                StatusMessage = "Review submitted successfully ✔";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Already submited review";
            }
            ResetForm();
        }
        public void ResetForm()
        {
            SelectedReview.CleanlinessRating = 0;
            SelectedReview.HostBehaviorRating = 0;
            SelectedReview.Comment = "";
            ImagePaths.Clear();
            SelectedImages.Clear();
            SelectedReview = SelectedReview;
        }

        private void SelectImages()
        {
            var dialog = new OpenFileDialog
            {
                Filter = "Image Files (*.png;*.jpg;*.jpeg)|*.png;*.jpg;*.jpeg",
                Multiselect = true
            };

            if (dialog.ShowDialog() != true) return;

            var newImages = _imageService.SaveImages(dialog.FileNames);

            foreach (var img in newImages)
            {
                ImagePaths.Add(img);
                SelectedImages.Add(img);
            }
            SelectedReview.Images = new List<Model.OwnerModel.Image>(ImagePaths);
        }
        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
