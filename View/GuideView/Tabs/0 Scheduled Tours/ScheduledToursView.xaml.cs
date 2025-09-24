using BookingApp.DTO.GuideDTO;
using BookingApp.Model;
using BookingApp.Model.GuideModel;
using BookingApp.Repository.GuideRepository;
using BookingApp.Repository.TouristRepository;
using BookingApp.Service.GuideService;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

namespace BookingApp.View
{
    public partial class ScheduledToursView : Page, INotifyPropertyChanged
    {
        public ObservableCollection<TourDTO> Tours { get; set; } = new();
        public ICollectionView FilteredTours { get; set; }
        public TourDTO SelectedTour { get; set; }

        private readonly TourRepository _tourRepository;
        private readonly TourExecutionRepository _executionRepository;

        public event PropertyChangedEventHandler PropertyChanged;

        public ScheduledToursView()
        {
            InitializeComponent();
            DataContext = this;

            _tourRepository = new TourRepository();
            _executionRepository = new TourExecutionRepository();

            LoadTours();
        }

        private void LoadTours()
        {
            var userTours = _tourRepository.GetByUser(GuideSession.LoggedInUser.ToUser());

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
            FilteredTours = CollectionViewSource.GetDefaultView(Tours);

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
            return tour
                .StartTimes.Where(dt => !_executionRepository.IsFinished(tour.Id, dt))
                .OrderBy(dt => dt)
                .FirstOrDefault();
        }

        private void ShowCreateTourForm(object sender, RoutedEventArgs e)
        {
            TourFormView createTourForm = new TourFormView(GuideSession.LoggedInUser.Id);
            if (createTourForm.ShowDialog() == true)
            {
                LoadTours();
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
