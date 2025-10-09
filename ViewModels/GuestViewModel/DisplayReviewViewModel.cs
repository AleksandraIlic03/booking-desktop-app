using System.Collections.Generic;
using System.Linq;
using System.Collections.ObjectModel;
using BookingApp.DTO.GuestDTO;
using BookingApp.Service.GuestService;
using BookingApp.Service.OwnerService;
using BookingApp.Model;
using System.ComponentModel;
using BookingApp.Model.GuestModel;
using BookingApp.Utill;
using System.Windows.Input;
using BookingApp.Model.OwnerModel;

namespace BookingApp.ViewModels.GuestViewModel
{
    class DisplayReviewViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<GuestReviewDTO> AllReviews { get; private set; } = new();
        public ObservableCollection<GuestReviewDTO> PendingReviews { get; private set; } = new();
        public ObservableCollection<GuestReviewDTO> CompletedReviews { get; private set; } = new();

        private readonly GuestRatingService _reviewService = new GuestRatingService();
        private readonly ReservationService _reservationService = new ReservationService();
        private readonly OwnerReviewService _ownerReviewService = new OwnerReviewService();
        private readonly AccommodationService _accommodationService = new AccommodationService();
        private readonly PdfReportService _pdfReportService = new PdfReportService();

        private readonly User _user;
        public ICommand GenerateReportCommand { get; }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        public DisplayReviewViewModel(User user)
        {
            _user = user;
            GenerateReportCommand = new RelayCommand<object>(_ => GeneratePdfReport());

            LoadReviews();
            ShowAll();
        }
        public void LoadReviews()
        {
            ClearReviews();

            var completedReservations = _reservationService.GetCompletedGuestReservations(_user.Id);

            var (pending, completed) = _ownerReviewService.LoadReviewsForGuest(_user.Id, completedReservations);

            foreach (var review in pending)
                PendingReviews.Add(review);

            foreach (var review in completed)
                CompletedReviews.Add(review);
        }
        private void ClearReviews()
        {
            AllReviews.Clear();
            PendingReviews.Clear();
            CompletedReviews.Clear();
        }
        private void ShowReviews(IEnumerable<GuestReviewDTO> reviews)
        {
            AllReviews.Clear();
            foreach (var r in reviews.OrderByDescending(r => r.Id))
                AllReviews.Add(r);
        }
        public void ShowAll() => ShowReviews(PendingReviews.Concat(CompletedReviews));
        public void ShowPending() => ShowReviews(PendingReviews);
        public void ShowCompleted() => ShowReviews(CompletedReviews);
        private void GeneratePdfReport() => _pdfReportService.GeneratePdfReportForUser(_user);

    }
}
