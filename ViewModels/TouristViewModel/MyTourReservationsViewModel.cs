using BookingApp.DTO.GuideDTO;
using BookingApp.Model;
using BookingApp.Service.TouristService;
using BookingApp.View.TouristView;
using BookingApp.ViewModels;
using BookingApp.ViewModels.TouristViewModel;
using System;
using System.Collections.ObjectModel;
using System.Windows;

namespace BookingApp.View
{
    public class MyTourReservationsViewModel
    {
        private readonly TouristService _tourService;

        public UserDTO LoggedInUser { get; }
        public ObservableCollection<TourReservationDisplay> ReservationsDisplay { get; set; }
        public ObservableCollection<TourRatingDisplay> PastTours { get; set; }

        public TourReservationDisplay SelectedReservationDisplay { get; set; }
        public TourRatingDisplay SelectedTourRating { get; set; }

        public MyTourReservationsViewModel(UserDTO user)
        {
            LoggedInUser = user;
            _tourService = new TouristService();

            // učitavanje podataka preko servisa
            ReservationsDisplay = new ObservableCollection<TourReservationDisplay>(
                _tourService.GetUpcomingReservations(user.ToUser()));

            PastTours = new ObservableCollection<TourRatingDisplay>(
                _tourService.GetPastTours(user.ToUser()));
        }

        public void RateSelectedTour()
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

            var execution = _tourService.GetExecutionById(SelectedTourRating.ExecutionId);
            TourRatingForm ratingForm = new TourRatingForm(new TourExecutionDTO(execution));
            ratingForm.ShowDialog();
        }

        public void ViewSelectedReservation()
        {
            if (SelectedReservationDisplay == null)
            {
                MessageBox.Show("Please select a reservation to view.");
                return;
            }

            try
            {
                TourInfoTracker tracker = new TourInfoTracker(SelectedReservationDisplay);
                tracker.Show();
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK);
            }
        }


        public void GoHome()
        {
            TouristHome home = new TouristHome(LoggedInUser);
            home.Show();
        }

        public void ShowNotifications()
        {
            TouristNotificationWindow notifications = new TouristNotificationWindow();
            notifications.Show();
        }
    }
}
