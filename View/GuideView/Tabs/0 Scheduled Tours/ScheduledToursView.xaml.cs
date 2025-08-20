using BookingApp.Model;
using BookingApp.Model.GuideModel;
using BookingApp.Repository.GuideRepository;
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
    public partial class ScheduledToursView : Page
    {
        public static ObservableCollection<Tour> Tours { get; set; } = new();
        public Tour SelectedTour { get; set; }
        public User LoggedInUser { get; set; }

        private readonly TourRepository _tourRepository;
        private readonly TourExecutionRepository _executionRepository;

        public ScheduledToursView(User user)
        {
            InitializeComponent();
            DataContext = this;

            LoggedInUser = user;
            _tourRepository = new TourRepository();
            _executionRepository = new TourExecutionRepository();
            
            LoadTours();
        }

        private void LoadTours()
        {
            var userTours = _tourRepository.GetByUser(LoggedInUser);

            foreach (var tour in userTours)
            {
                tour.NextActiveStartTime = CalculateNextActiveStartTime(tour);
            }

            Tours = new ObservableCollection<Tour>(userTours);
        }

        private DateTime? CalculateNextActiveStartTime(Tour tour)
        {
            return tour.StartTimes
                .Where(dt => !_executionRepository.IsFinished(tour.Id, dt))
                .OrderBy(dt => dt)
                .FirstOrDefault();
        }

        private void ShowCreateTourForm(object sender, RoutedEventArgs e)
        {
            TourFormView createTourForm = new TourFormView(LoggedInUser.Id);
            createTourForm.Show();
        }

        private void ShowViewTourForm(object sender, RoutedEventArgs e)
        {
            if (SelectedTour != null)
            {
                TourFormView viewTourForm = new TourFormView(SelectedTour);
                viewTourForm.Show();
            }
        }

        private void ShowCancelTourForm(object sender, RoutedEventArgs e)
        {
            if (SelectedTour == null)
            {
                MessageBox.Show("Please select a tour to cancel appointments.",
                    "No Tour Selected", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var now = DateTime.Now;
            var cancellableStartTimes = SelectedTour.StartTimes
                .Where(startTime => (startTime - now).TotalHours >= 48)
                .ToList();

            if (!cancellableStartTimes.Any())
            {
                MessageBox.Show("No appointments can be cancelled. Only appointments 48+ hours away can be cancelled.",
                    "No Cancellable Appointments", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            CancelTourView cancelWindow = new CancelTourView(SelectedTour);
            cancelWindow.ShowDialog();

            RefreshTours();
        }

        private void RefreshTours()
        {
            Tours.Clear();
            var updatedTours = _tourRepository.GetByUser(LoggedInUser);
            foreach (var tour in updatedTours)
            {
                Tours.Add(tour);
            }
        }
    }
}
