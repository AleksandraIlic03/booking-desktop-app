using BookingApp.DTO.GuideDTO;
using BookingApp.Model;
using BookingApp.Model.GuideModel;
using BookingApp.Model.TouristModel;
using BookingApp.Repository;
using BookingApp.Repository.GuideRepository;
using BookingApp.Repository.TouristRepository;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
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
    public partial class TodayToursView : Page, INotifyPropertyChanged
    {
        public ObservableCollection<TourDTO> TodayTours { get; set; } = new();
        public TourDTO SelectedTour { get; set; }
        public UserDTO LoggedInUser { get; set; }

        private GuideHomeView _parentWindow;

        private readonly TourRepository _tourRepository;
        private readonly TourExecutionRepository _executionRepository;
        private readonly TourReservationRepository _reservationRepository;

        public event PropertyChangedEventHandler PropertyChanged;

        public TodayToursView(UserDTO user, GuideHomeView parent)
        {
            InitializeComponent();
            DataContext = this;
            LoggedInUser = user;
            _parentWindow = parent;
            _tourRepository = new TourRepository();
            _executionRepository = new TourExecutionRepository();
            _reservationRepository = new TourReservationRepository();

            LoadTours();
        }

        private void LoadTours()
        {
            var userTours = _tourRepository.GetByUser(LoggedInUser.ToUser()).Where(t => t.StartTimes.Any(dt => dt.Date == DateTime.Today && !_executionRepository.IsFinished(t.Id, dt)));

            var tourDTOs = userTours.Select(t =>
            {
                t.NextActiveStartTime = CalculateNextActiveStartTime(t);
                return new TourDTO(t);
            }).ToList();

            TodayTours.Clear();
            foreach (var tourDTO in tourDTOs)
            {
                TodayTours.Add(tourDTO);
            }

            OnPropertyChanged(nameof(TodayTours));
        }

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private DateTime? CalculateNextActiveStartTime(Tour tour)
        {
            return tour.StartTimes
                .Where(dt => !_executionRepository.IsFinished(tour.Id, dt))
                .OrderBy(dt => dt)
                .FirstOrDefault();
        }

        private void ShowViewTourForm(object sender, RoutedEventArgs e)
        {
            if (SelectedTour != null)
            {
                TourFormView viewTourForm = new TourFormView(SelectedTour);
                viewTourForm.ShowDialog();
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

            var tourExecution = new TourExecution(SelectedTour.ToModel(), startTime)
            {
                Tourists = tourists
            };
            _executionRepository.Save(tourExecution);

            var tourExecutionDTO = new TourExecutionDTO(tourExecution);
            _parentWindow.CurrentActiveExecution = tourExecutionDTO;
            _parentWindow.SellectedTab.Content = new ActiveTourView(LoggedInUser, tourExecutionDTO, _parentWindow);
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

        private bool HasReservations(TourDTO tour)
        {
            var reservations = _reservationRepository.GetByTourId(tour.Id);
            if (reservations.Count == 0 || tour.NextActiveStartTime != reservations[0].ReservationDate)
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

        private DateTime FindStartTime(TourDTO tour)
        {
            return tour.StartTimes.FirstOrDefault(dt => dt.Date == DateTime.Today && !_executionRepository.IsFinished(tour.Id, dt));
        }
    }
}
