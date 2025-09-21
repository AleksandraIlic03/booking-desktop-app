using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using BookingApp.DTO.GuideDTO;
using BookingApp.Model;
using BookingApp.Model.GuideModel;
using BookingApp.Repository.GuideRepository;
using BookingApp.Repository.TouristRepository;

namespace BookingApp.View
{
    public partial class ScheduledToursView : Page, INotifyPropertyChanged
    {
        public ObservableCollection<TourDTO> Tours { get; set; } = new();
        public TourDTO SelectedTour { get; set; }
        public UserDTO LoggedInUser { get; set; }

        private readonly TourRepository _tourRepository;
        private readonly TourExecutionRepository _executionRepository;

        public event PropertyChangedEventHandler PropertyChanged;

        public ScheduledToursView(UserDTO user)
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
            var userTours = _tourRepository.GetByUser(LoggedInUser.ToUser());

            var tourDTOs = userTours
                .Where(t => t.StartTimes[t.StartTimes.Count - 1] >= DateTime.Now)
                .Select(t =>
                {
                    t.NextActiveStartTime = CalculateNextActiveStartTime(t);
                    return new TourDTO(t);
                })
                .ToList();

            Tours.Clear();
            foreach (var tourDto in tourDTOs)
            {
                Tours.Add(tourDto);
            }

            OnPropertyChanged(nameof(Tours));
        }

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private DateTime? CalculateNextActiveStartTime(Tour tour)
        {
            return tour
                .StartTimes.Where(dt => !_executionRepository.IsFinished(tour.Id, dt))
                .OrderBy(dt => dt)
                .FirstOrDefault();
        }

        private void ShowCreateTourForm(object sender, RoutedEventArgs e)
        {
            TourFormView createTourForm = new TourFormView(LoggedInUser.Id);
            if (createTourForm.ShowDialog() == true)
            {
                LoadTours();
            }
        }

        private void ShowViewTourForm(object sender, RoutedEventArgs e)
        {
            if (SelectedTour != null)
            {
                TourFormView viewTourForm = new TourFormView(SelectedTour);
                viewTourForm.ShowDialog();
            }
        }

        private void CancelStartTime(object sender, RoutedEventArgs e)
        {
            if (SelectedTour == null)
            {
                MessageBox.Show(
                    "Please select a tour to cancel appointments.",
                    "No Tour Selected",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning
                );
                return;
            }

            var now = DateTime.Now;
            var cancellableStartTimes = SelectedTour
                .StartTimes.Where(startTime => (startTime - now).TotalHours >= 48)
                .ToList();

            if (!cancellableStartTimes.Any())
            {
                MessageBox.Show(
                    "No appointments can be cancelled. Only appointments 48+ hours away can be cancelled.",
                    "No Cancellable Appointments",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information
                );
                return;
            }

            CancelTourView cancelWindow = new CancelTourView(SelectedTour);
            cancelWindow.ShowDialog();

            LoadTours();
        }

        private void DeleteTour(object sender, RoutedEventArgs e)
        {
            if (SelectedTour == null)
            {
                MessageBox.Show(
                    "Please select a tour to delete.",
                    "No Tour Selected",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning
                );
                return;
            }
            var result = MessageBox.Show(
                $"Are you sure you want to delete the tour '{SelectedTour.Name}'? This action cannot be undone.",
                "Confirm Deletion",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning
            );
            if (result == MessageBoxResult.Yes)
            {
                _tourRepository.Delete(SelectedTour.ToModel());
                var reservationRepository = new TourReservationRepository();
                var reservations = reservationRepository.GetByTourId(SelectedTour.Id);
                foreach (var reservation in reservations)
                {
                    reservationRepository.Delete(reservation);
                }
                LoadTours();
            }
        }
    }
}
