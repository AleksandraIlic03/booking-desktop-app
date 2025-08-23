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
using BookingApp.ViewModels.OwnerViewModels;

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

           
            LoadAllReviewedOwnerReviews();

            this.DataContext = this;
        }

       
        private void LoadAllReviewedOwnerReviews()
        {
            _ownerReviews.Clear();

            var allGuestRatings = _guestRatingRepo.GetAll()
                .Where(gr => gr.RaterID == _user.Id)
                .Select(gr => gr.StayId)
                .Distinct()
                .ToList();

            if (!allGuestRatings.Any())
                return;

            var allReviews = _ownerReviewRepo.GetAll()
                .Where(review => allGuestRatings.Contains(review.ReservationId))
                .ToList();

            foreach (var review in allReviews)
            {
                var guestRating = _guestRatingRepo.GetAll()
                    .FirstOrDefault(gr => gr.StayId == review.ReservationId && gr.RaterID == _user.Id);

                if (guestRating == null)
                    continue;

                var vm = OwnerReviewViewModel.FromOwnerReview(review);
                _ownerReviews.Add(vm);
            }
        }

        private void LoadPendingReservations()
        {
            var pendingReservations = _reservationRepo.GetPendingReviewsByOwner(_user.Id);

            Debug.WriteLine($"Broj rezervacija za ocenjivanje: {pendingReservations.Count}");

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

          
            LoadAllReviewedOwnerReviews();

           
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

            RatingsTabButton.Background = (Brush)new BrushConverter().ConvertFromString("#E89CAE");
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

            ReviewsTabButton.Background = (Brush)new BrushConverter().ConvertFromString("#E89CAE");
            ReviewsTabButton.Foreground = Brushes.White;
            ReviewsTabButton.FontWeight = FontWeights.Bold;

            RatingsTabButton.Background = Brushes.Transparent;
            RatingsTabButton.Foreground = Brushes.Black;
            RatingsTabButton.FontWeight = FontWeights.Normal;
        }

        private void HomeButton_Click(object sender, RoutedEventArgs e)
        {
            _hostWindow.MainContent.Content = new OwnerView(_user, _hostWindow);
        }

        private void MenuButton_Click(object sender, RoutedEventArgs e)
        {
            SidebarMenu.Visibility = Visibility.Visible;

            var animation = new System.Windows.Media.Animation.DoubleAnimation
            {
                From = -280,
                To = 0,
                Duration = TimeSpan.FromMilliseconds(300),
                AccelerationRatio = 0.3
            };

            var transform = SidebarMenu.RenderTransform as TranslateTransform;
            if (transform != null)
            {
                transform.BeginAnimation(System.Windows.Media.TranslateTransform.XProperty, animation);
            }
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            var registerAccommodationView = new RegisterAccommodationView(_user, _hostWindow, typeof(OwnerView));
            _hostWindow.NavigateTo(registerAccommodationView);
        }

        private void HelpButton_Click(object sender, RoutedEventArgs e)
        {
            var helpView = new HelpView(_user, Window.GetWindow(this) as MobileHostWindow);
            (Window.GetWindow(this) as MobileHostWindow).NavigateTo(helpView);
        }

        private void SuggestionsButton_Click(object sender, RoutedEventArgs e)
        {
            // implementacija ako je potrebna
        }

        private void GeneratePdfButton_Click(object sender, RoutedEventArgs e)
        {
            // implementacija ako je potrebna
        }

        private void RequestsButton_Click(object sender, RoutedEventArgs e)
        {
            var window = Window.GetWindow(this) as MobileHostWindow;
            if (window != null)
            {
                window.NavigateTo(new RescheduleRequestsView(_user, _hostWindow));
            }
        }

        private void CloseSidebar_Click(object sender, RoutedEventArgs e)
        {
            SidebarMenu.Visibility = Visibility.Collapsed;
        }

        private void RateGuestsButton_Click(object sender, RoutedEventArgs e)
        {
            var window = Window.GetWindow(this) as MobileHostWindow;
            if (window != null)
            {
                window.NavigateTo(new GuestRatingView(_user, _hostWindow));
            }
        }

        private void RateGuest_Click(object sender, RoutedEventArgs e)
        {
            // Logika za ocenjivanje gosta, ako je potrebna
        }
    }
}
