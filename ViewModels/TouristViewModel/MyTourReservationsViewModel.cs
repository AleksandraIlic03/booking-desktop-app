using BookingApp.DTO.GuideDTO;
using BookingApp.Localization;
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

            ReservationsDisplay = new ObservableCollection<TourReservationDisplay>(
                _tourService.GetUpcomingReservations(user.ToUser()));

            PastTours = new ObservableCollection<TourRatingDisplay>(
                _tourService.GetPastTours(user.ToUser()));
        }

        public void RateSelectedTour()
        {
            if (SelectedTourRating == null)
            {
                MessageBox.Show(TranslationSource.Instance["SelectTourRate"]);
                return;
            }
            if (SelectedTourRating.ExecutionId <= 0)
            {
                MessageBox.Show(TranslationSource.Instance["InvalidExecution"]);
                return;
            }

            var execution = _tourService.GetExecutionById(SelectedTourRating.ExecutionId);
            TourRatingForm ratingForm = new TourRatingForm(new TourExecutionDTO(execution));
            ratingForm.Owner = Application.Current.MainWindow;
            ratingForm.ShowDialog();
        }

        public void ViewSelectedReservation()
        {
            if (SelectedReservationDisplay == null)
            {
                MessageBox.Show(TranslationSource.Instance["ViewReservation"]);
                return;
            }

            try
            {
                TourInfoTracker tracker = new TourInfoTracker(SelectedReservationDisplay);
                tracker.Owner = Application.Current.MainWindow;
                tracker.ShowDialog();
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, TranslationSource.Instance["Error"], MessageBoxButton.OK);
            }
        }
    }
}
