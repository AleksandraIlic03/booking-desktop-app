using BookingApp.DTO.GuideDTO;
using BookingApp.Model;
using BookingApp.Model.GuideModel;
using BookingApp.Model.TouristModel;
using BookingApp.Repository;
using BookingApp.Repository.GuideRepository;
using BookingApp.Repository.TouristRepository;
using BookingApp.Service.GuideService;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Threading;


namespace BookingApp.View
{
    public partial class TodayToursView : Page, INotifyPropertyChanged
    {
        private readonly DispatcherTimer _timer;
        public ObservableCollection<TourDTO> TodayTours { get; set; } = new();
        public ICollectionView FilteredTours { get; set; }
        public TourDTO SelectedTour { get; set; }

        private readonly TourRepository _tourRepository;
        private readonly TourExecutionRepository _executionRepository;
        private readonly TourReservationRepository _reservationRepository;

        public event PropertyChangedEventHandler PropertyChanged;

        public TodayToursView()
        {
            InitializeComponent();
            DataContext = this;
            _tourRepository = new TourRepository();
            _executionRepository = new TourExecutionRepository();
            _reservationRepository = new TourReservationRepository();

            LoadTours();

            _timer = new DispatcherTimer();
            _timer.Interval = TimeSpan.FromSeconds(10);
            _timer.Tick += (s, e) => LoadTours();
            _timer.Start();
        }

        private void LoadTours()
        {
            var userTours = _tourRepository.GetByUser(GuideSession.LoggedInUser.ToUser())
                .Where(t => t.StartTimes.Any(dt => dt.Date == DateTime.Today
                    && dt >= DateTime.Now.AddMinutes(-5)
                    && !_executionRepository.IsFinished(t.Id, dt)));

            var tourDTOs = userTours
                .Select(t =>
                {
                    t.NextActiveStartTime = CalculateNextActiveStartTime(t);
                    return new TourDTO(t);
                })
                .ToList();

            TodayTours.Clear();
            foreach (var tourDTO in tourDTOs)
            {
                TodayTours.Add(tourDTO);
            }

            OnPropertyChanged(nameof(TodayTours));
            FilteredTours = CollectionViewSource.GetDefaultView(TodayTours);

            FilteredTours.SortDescriptions.Clear();
            FilteredTours.SortDescriptions.Add(
                new System.ComponentModel.SortDescription(
                    nameof(TourDTO.NextActiveStartTime),
                    System.ComponentModel.ListSortDirection.Ascending
                )
            );
        }

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private DateTime? CalculateNextActiveStartTime(Tour tour)
        {
            DateTime toleranceTime = DateTime.Now.AddMinutes(-5);
            return tour.StartTimes
                .Where(dt => dt.Date == DateTime.Today && dt >= toleranceTime && !_executionRepository.IsFinished(tour.Id, dt))
                .OrderBy(dt => dt)
                .FirstOrDefault();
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
            GuideSession.CurrentActiveExecution = tourExecutionDTO;
            Navigator.Navigate(new ActiveTourView(tourExecutionDTO));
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

        private void ListBox_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (SelectedTour != null)
            {
                Navigator.Navigate(new TourDetailsView(SelectedTour));
            }
        }

        private void ListBox_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == System.Windows.Input.Key.Enter && SelectedTour != null)
            {
                Navigator.Navigate(new TourDetailsView(SelectedTour));
            }
        }
        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            string filterText = (sender as TextBox)?.Text.ToLower() ?? "";

            if (string.IsNullOrWhiteSpace(filterText))
            {
                FilteredTours.Filter = null;
            }
            else
            {
                FilteredTours.Filter = obj =>
                {
                    if (obj is TourDTO tour)
                    {
                        return tour.Name.ToLower().Contains(filterText) ||
                               tour.Location.City.ToLower().Contains(filterText) ||
                               tour.Location.Country.ToLower().Contains(filterText) ||
                               tour.Language.EnglishName.Split('(')[0].Trim().ToLower().Contains(filterText);
                    }
                    return false;
                };
            }

            FilteredTours.Refresh();
        }
    }
}
