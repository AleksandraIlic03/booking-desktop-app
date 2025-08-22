using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using BookingApp.Model;
using BookingApp.Model.GuideModel;
using BookingApp.Model.TouristModel;
using BookingApp.Repository;
using BookingApp.Repository.GuideRepository;
using BookingApp.Repository.TouristRepository;
using BookingApp.View.TouristView;

namespace BookingApp.View
{
    /// <summary>
    /// Interaction logic for MyTourReservations.xaml
    /// </summary>
    public partial class MyTourReservations : Window
    {
        public User LoggedInUser { get; set; }
        public ObservableCollection<Model.TourReservation> Reservations { get; set; }
        public ObservableCollection<TourReservationDisplay> ReservationsDisplay { get; set; }
        public ObservableCollection<TourRatingDisplay> PastTours { get; set; }

        private readonly TourReservationRepository _reservationRepository;
        private readonly TourRepository _tourRepository;
        private readonly TourExecutionRepository _tourExecutionRepository;
        private readonly TourReviewRepository _tourReviewRepository;
        //public Model.TourReservation SelectedReservation { get; set; }

        public TourRatingDisplay SelectedTourRating { get; set; }
        public TourReservationDisplay SelectedReservationDisplay { get; set; }
        //public TourExecution SelectedTourExecution { get; set; }

        List<Tour> Tours { get; set; }

        public MyTourReservations(User user)
        {
            InitializeComponent();
            LoggedInUser = user;
            Title = "My Tour Reservations";
            DataContext = this;
            _reservationRepository = new TourReservationRepository();
            _tourRepository = new TourRepository();
            _tourExecutionRepository = new TourExecutionRepository();
            _tourReviewRepository = new TourReviewRepository();
            Tours = _tourRepository.GetAll();
            Reservations = new ObservableCollection<Model.TourReservation>(_reservationRepository.GetAll().Where(r => r.ReservationDate.Date >= DateTime.Today.Date));
            //var upcomingTourExecutions = _tourExecutionRepository.GetAll()
                //.Where(te => te.IsActive);
            ReservationsDisplay = new ObservableCollection<TourReservationDisplay>(
                Reservations.Select(r =>
                {
                    // Find the matching TourExecution for this reservation
                    var execution = _tourExecutionRepository.GetAll()
                        .FirstOrDefault(te => te.TourId == r.TourId && te.StartTime.Date == r.ReservationDate.Date);

                    return new TourReservationDisplay
                    {
                        ExecutionId = execution?.Id ?? 0, // 0 or another sentinel value if not found
                        Name = Tours.FirstOrDefault(t => t.Id == r.TourId)?.Name ?? "Unknown Tour",
                        Location = Tours.FirstOrDefault(t => t.Id == r.TourId)?.Location.ToString() ?? "Unknown Location",
                        Length = Tours.First(t => t.Id == r.TourId).Duration,
                        Date = r.ReservationDate.Date,
                        Time = r.ReservationDate.TimeOfDay.ToString(@"hh\:mm"),
                    };
                })
            );
            var pastTourExecutions = _tourExecutionRepository.GetAll()
                .Where(te => te.IsFinished); // TODO filter to see if tourist attended the tour

            PastTours = new ObservableCollection<TourRatingDisplay>(pastTourExecutions.Select(r => new TourRatingDisplay
            {
                ExecutionId = r.Id,
                Name = r.Tour?.Name ?? "Unknown Tour",
                Location = r.Tour?.Location?.ToString() ?? "Unknown Location",
                StartTime = r.StartTime,
                Rating = _tourReviewRepository.GetByExecutionId(r.Id).Any()
                    ? double.Round((_tourReviewRepository.GetByExecutionId(r.Id)[0].TourInterestingness +
                                    _tourReviewRepository.GetByExecutionId(r.Id)[0].GuideLanguage +
                                    _tourReviewRepository.GetByExecutionId(r.Id)[0].GuideKnowledge) / 3.0, 2)
                    : 0.0
            }));

        }

        private void Rating_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedTourRating == null)
            {
                MessageBox.Show("Please select a tour to rate.");
                return;
            }
            if (SelectedTourRating.ExecutionId <= 0)
            {
                MessageBox.Show("Invalid tour execution selected.");
                return;
            }
            var temp = _tourExecutionRepository.GetById(SelectedTourRating.ExecutionId);
            TourRatingForm ratingForm = new TourRatingForm(temp);
            ratingForm.ShowDialog();
        }

        private void View_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedReservationDisplay == null)
            {
                MessageBox.Show("Please select a reservation to view.");
                return;
            }
            try
            {
                TourInfoTracker tourInfoTracker = new TourInfoTracker(SelectedReservationDisplay);
                tourInfoTracker.Show();
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK);
            }
        }

        private void Home_Click(object sender, RoutedEventArgs e)
        {
            TouristHome touristHome = new TouristHome(LoggedInUser);
            touristHome.Show();
            Close();
        }

        private void Notifications_Click(object sender, RoutedEventArgs e)
        {
            TouristNotificationWindow touristNotifications = new TouristNotificationWindow();
            touristNotifications.Show();
        }
    }
}
