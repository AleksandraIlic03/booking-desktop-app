using BookingApp.Model;
using BookingApp.Model.OwnerModel;
using BookingApp.Repository;
using BookingApp.Repository.GuestRepository;
using BookingApp.Repository.OwnerRepository;
using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using BookingApp.ViewModel;

namespace BookingApp.View
{
    public partial class GuestRatingView : UserControl
    {
        private User _user;
        private MobileHostWindow _hostWindow;
        private ReservationRepository _reservationRepo;
        private GuestRatingRepository _guestRatingRepo;
        private AccommodationRepository _accommodationRepo = new AccommodationRepository();
        private UserRepository _userRepo = new UserRepository();

        private ObservableCollection<ReservationDTO> _pendingReservations;

        private OwnerReviewRepository _ownerReviewRepo = new OwnerReviewRepository();
        private ObservableCollection<OwnerReviewViewModel> _ownerReviews = new();
        public ObservableCollection<OwnerReviewViewModel> OwnerReviews => _ownerReviews;


        public GuestRatingView(User user, MobileHostWindow hostWindow)
        {
            InitializeComponent();

            _user = user;
            _hostWindow = hostWindow;

            _reservationRepo = new ReservationRepository();
            _guestRatingRepo = new GuestRatingRepository();

            LoadPendingReservations();

            LoadOwnerReviews();

            this.DataContext = this;
        }


        private void LoadOwnerReviews()
        {
            var reviews = _ownerReviewRepo.GetAll();

            _ownerReviews.Clear();

            foreach (var review in reviews)
            {
                Debug.WriteLine($"OwnerReview Id: {review.Id}, ReservationId: {review.ReservationId}, Comment: {review.Comment}");

                // Uzmi rezervaciju
                var reservation = _reservationRepo.GetById(review.ReservationId);
                if (reservation == null)
                    continue;

                // Proveri da li je vlasnik ocenio gosta za istu rezervaciju
                var guestRating = _guestRatingRepo.GetAll()
                    .FirstOrDefault(gr => gr.StayId == review.ReservationId && gr.RaterID == _user.Id);

                if (guestRating == null)
                {
                    // Vlasnik nije ocenio gosta za ovu rezervaciju, preskoči prikaz ove recenzije
                    continue;
                }

                // Ako je vlasnik ocenio gosta, prikaži recenziju koju je gost ostavio o vlasniku
                var vm = OwnerReviewViewModel.FromOwnerReview(review);
                _ownerReviews.Add(vm);
            }
        }





        private void LoadPendingReservations()
        {
            var pendingReservations = _reservationRepo.GetPendingReviewsByOwner(_user.Id);

            Debug.WriteLine($"Broj rezervacija za ocenjivanje: {pendingReservations.Count}");

            // Briši istekle rezervacije
            var expiredReservations = pendingReservations.Where(r => r.RemainingDays <= 0).ToList();
            foreach (var expired in expiredReservations)
            {
                _reservationRepo.Delete(expired);
            }

            pendingReservations = _reservationRepo.GetPendingReviewsByOwner(_user.Id);

            var filteredReservations = pendingReservations
                .Where(r => r.RemainingDays > 0 && !r.IsReviewedByOwner)
                .OrderBy(r => r.RemainingDays)
                .ToList();

            _pendingReservations = new ObservableCollection<ReservationDTO>(
                filteredReservations.Select(r =>
                {
                    var guest = _userRepo.GetById(r.GuestId);
                    return new ReservationDTO
                    {
                        Id = r.Id,
                        GuestId = guest?.Id ?? 0,
                        GuestName = guest?.Username ?? "Nepoznat gost",
                        AccommodationName = _accommodationRepo.GetAccommodationNameById(r.AccommodationId.ToString()),
                        StartDate = r.StartDate,
                        EndDate = r.EndDate,
                        IsReviewedByOwner = r.IsReviewedByOwner,
                        RatingDeadlineInfo = r.RatingDeadlineInfo,
                        Cleanliness = 0,
                        RuleRespect = 0,
                        Comment = ""
                    };

                })
            );

            GuestsToRateItemsControl.ItemsSource = _pendingReservations;
        }

        private bool ValidateRating(int cleanliness, int ruleRespect)
        {
            return cleanliness >= 1 && cleanliness <= 5 && ruleRespect >= 1 && ruleRespect <= 5;
        }

        private void SaveRatingButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not Button button) return;

            var reservationDTO = button.DataContext as ReservationDTO;
            if (reservationDTO == null)
            {
                MessageBox.Show("Greška: nije moguće pronaći podatke o rezervaciji.");
                return;
            }

            if (!ValidateRating(reservationDTO.Cleanliness, reservationDTO.RuleRespect))
            {
                MessageBox.Show("Molimo izaberite ocene za čistoću i poštovanje pravila (1-5).");
                return;
            }

            string comment = reservationDTO.Comment?.Trim() ?? "";
            if (comment == "Komentar") comment = "";

            var existingRating = _guestRatingRepo.GetAll()
                .FirstOrDefault(r => r.StayId == reservationDTO.Id && r.RaterID == _user.Id);

            if (existingRating == null)
            {
                var rating = new GuestRating
                {
                    RaterID = _user.Id,
                    GuestID = reservationDTO.GuestId,
                    AccommodationId = _accommodationRepo.GetIdByName(reservationDTO.AccommodationName),
                    Cleanliness = reservationDTO.Cleanliness,
                    RuleRespect = reservationDTO.RuleRespect,
                    Comment = comment,
                    RatingDate = DateTime.Now,
                    DeadlineDate = reservationDTO.EndDate.AddDays(5),
                    StayId = reservationDTO.Id
                };

                var savedRating = _guestRatingRepo.Save(rating);
                if (savedRating.Id == 0)
                {
                    MessageBox.Show("Greška pri čuvanju ocene!");
                    return;
                }
            }
            else
            {
                existingRating.Cleanliness = reservationDTO.Cleanliness;
                existingRating.RuleRespect = reservationDTO.RuleRespect;
                existingRating.Comment = comment;
                existingRating.RatingDate = DateTime.Now;
                existingRating.DeadlineDate = reservationDTO.EndDate.AddDays(5);

                _guestRatingRepo.Update(existingRating);
            }

            var reservation = _reservationRepo.GetById(reservationDTO.Id);
            if (reservation != null)
            {
                reservation.IsReviewedByOwner = true;
                _reservationRepo.Update(reservation);
            }

            MessageBox.Show("Gost je uspešno ocenjen.");

            _pendingReservations.Remove(reservationDTO);

            LoadOwnerReviews();

            RatingsTabButton.Background = Brushes.Transparent;
            RatingsTabButton.Foreground = Brushes.Black;
            RatingsTabButton.FontWeight = FontWeights.Normal;

            ReviewsTabButton.Background = (Brush)new BrushConverter().ConvertFromString("#B39DDB");
            ReviewsTabButton.Foreground = Brushes.White;
            ReviewsTabButton.FontWeight = FontWeights.Bold;

            RatingsContent.Visibility = Visibility.Collapsed;
            ReviewsContent.Visibility = Visibility.Visible;
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            if (Window.GetWindow(this) is MobileHostWindow window)
            {
                window.NavigateTo(new OwnerView(_user, _hostWindow));
            }
        }

        private void ExitButton_Click(object sender, RoutedEventArgs e)
        {
            Window.GetWindow(this)?.Close();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (Window.GetWindow(this) is MobileHostWindow window)
            {
                window.NavigateTo(new OwnerView(_user, _hostWindow));
            }
        }

        private void AccommodationButton_Click(object sender, RoutedEventArgs e)
        {
            if (Window.GetWindow(this) is MobileHostWindow window)
            {
                window.NavigateTo(new AccommodationView(_user, window));
            }
        }

        private void CommentBox_GotFocus(object sender, RoutedEventArgs e)
        {
            if (sender is TextBox box && box.Foreground == Brushes.Gray)
            {
                box.Text = "";
                box.Foreground = Brushes.Black;
            }
        }

        private void CommentBox_LostFocus(object sender, RoutedEventArgs e)
        {
            if (sender is TextBox box && string.IsNullOrWhiteSpace(box.Text))
            {
                box.Text = "Komentar";
                box.Foreground = Brushes.Gray;
            }
        }

        private void RatingsTabButton_Click(object sender, RoutedEventArgs e)
        {
            RatingsContent.Visibility = Visibility.Visible;
            ReviewsContent.Visibility = Visibility.Collapsed;

            RatingsTabButton.Background = (Brush)new BrushConverter().ConvertFromString("#B39DDB");
            RatingsTabButton.Foreground = Brushes.White;
            RatingsTabButton.FontWeight = FontWeights.Bold;

            ReviewsTabButton.Background = Brushes.Transparent;
            ReviewsTabButton.Foreground = Brushes.Black;
            ReviewsTabButton.FontWeight = FontWeights.Normal;
        }

        private void ReviewsTabButton_Click(object sender, RoutedEventArgs e)
        {
            RatingsContent.Visibility = Visibility.Collapsed;
            ReviewsContent.Visibility = Visibility.Visible;

            ReviewsTabButton.Background = (Brush)new BrushConverter().ConvertFromString("#B39DDB");
            ReviewsTabButton.Foreground = Brushes.White;
            ReviewsTabButton.FontWeight = FontWeights.Bold;

            RatingsTabButton.Background = Brushes.Transparent;
            RatingsTabButton.Foreground = Brushes.Black;
            RatingsTabButton.FontWeight = FontWeights.Normal;
        }

      

    }
}
