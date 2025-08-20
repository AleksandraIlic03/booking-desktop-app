using BookingApp.Model;
using BookingApp.Model.GuideModel;
using BookingApp.Model.TouristModel;
using BookingApp.Repository;
using BookingApp.Repository.GuideRepository;
using BookingApp.Repository.TouristRepository;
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

namespace BookingApp.View
{
    public partial class TodayToursView : Page
    {
        public static ObservableCollection<Tour> Tours { get; set; } = new();
        public static ObservableCollection<Tour> TodayTours { get; set; } = new();
        public Tour SelectedTour { get; set; }
        public User LoggedInUser { get; set; }

        private GuideHomeView _parentWindow;

        private readonly TourRepository _repository;
        private readonly TourExecutionRepository _executionRepository;
        private readonly TourReservationRepository _reservationRepository;
        public TodayToursView(User user, GuideHomeView parent)
        {
            InitializeComponent();
            DataContext = this;
            LoggedInUser = user;
            _parentWindow = parent;
            _repository = new TourRepository();
            _executionRepository = new TourExecutionRepository();
            _reservationRepository = new TourReservationRepository();

            Tours = new ObservableCollection<Tour>(_repository.GetByUser(user));
            TodayTours = new ObservableCollection<Tour>(
                Tours.Where(t => t.StartTimes.Any(dt => dt.Date == DateTime.Today && !_executionRepository.IsFinished(t.Id, dt)))
            );
        }

        private void ShowViewTourForm(object sender, RoutedEventArgs e)
        {
            if (SelectedTour != null)
            {
                TourFormView viewTourForm = new TourFormView(SelectedTour);
                viewTourForm.Show();
            }
        }

        private void ShowStartTourExecution(object sender, RoutedEventArgs e)
        {
            if (!IsTourSelected() || !HasReservations(SelectedTour))
            {
                return;
            }

            var reservations = _reservationRepository.GetByTourId(SelectedTour.Id);
            var tourists = reservations.SelectMany(r => r.Tourists).ToList();

            AssignTouristIds(tourists);

            var startTime = FindStartTime(SelectedTour);

            var tourExecution = new TourExecution(SelectedTour, startTime)
            {
                Tourists = tourists
            };

            _executionRepository.Save(tourExecution);
            _parentWindow.CurrentActiveExecution = tourExecution;
            _parentWindow.SellectedTab.Content = new ActiveTourView(LoggedInUser, tourExecution, SelectedTour, _parentWindow);
        }

        private bool IsTourSelected()
        {
            if (SelectedTour == null)
            {
                MessageBox.Show("Please select a tour.");
                return false;
            }
            return true;
        }

        private bool HasReservations(Tour tour)
        {
            var reservations = _reservationRepository.GetByTourId(tour.Id);
            if (reservations.Count == 0)
            {
                MessageBox.Show("Cannot start tour. No reservations for this tour.");
                return false;
            }
            return true;
        }

        private void AssignTouristIds(List<TouristInfo> tourists)
        {
            int idCounter = 0;
            foreach (var tourist in tourists)
            {
                tourist.Id = idCounter++;
            }
        }

        private DateTime FindStartTime(Tour tour)
        {
            return tour.StartTimes.FirstOrDefault(dt => dt.Date == DateTime.Today && !_executionRepository.IsFinished(tour.Id, dt));
        }
    }
}
