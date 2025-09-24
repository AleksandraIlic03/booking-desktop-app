using BookingApp.DTO.GuideDTO;
using BookingApp.Model;
using BookingApp.Model.GuideModel;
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

namespace BookingApp.View
{
    public partial class FinishedToursView : Page
    {
        public static ObservableCollection<TourDTO> FinishedTours { get; set; } = new();
        public static ObservableCollection<TourExecutionDTO> FinishedExecutions { get; set; } = new();
        public ICollectionView FilteredExecutions { get; set; }
        public TourExecutionDTO SelectedExecution { get; set; }

        private readonly TourRepository _tourRepository;
        private readonly TourExecutionRepository _executionRepository;
        private readonly TourReviewRepository _reviewRepository;

        public FinishedToursView()
        {
            InitializeComponent();
            DataContext = this;
            _tourRepository = new TourRepository();
            _executionRepository = new TourExecutionRepository();
            _reviewRepository = new TourReviewRepository();

            InitializeFinished();
            InitializeYearFilter();
        }

        private void InitializeFinished()
        {
            var userTours = _tourRepository.GetByUser(GuideSession.LoggedInUser.ToUser());

            var userTourIds = userTours.Select(t => t.Id).ToHashSet();

            FinishedExecutions = new ObservableCollection<TourExecutionDTO>(
                _executionRepository
                    .GetFinished()
                    .Where(e => userTourIds.Contains(e.Tour.Id)).OrderByDescending(e => e.TouristAttendances.Count).Select(e => new TourExecutionDTO(e))
            );

            FinishedTours = new ObservableCollection<TourDTO>(userTours.Where(t => FinishedExecutions.Any(e => e.Tour.Id == t.Id)).Select(t => new TourDTO(t)));
            FilteredExecutions = CollectionViewSource.GetDefaultView(FinishedExecutions);
        }

        private void InitializeYearFilter()
        {
            YearFilterComboBox.Items.Clear();
            YearFilterComboBox.Items.Add("All Time");

            var years = _executionRepository
                .GetFinished()
                .Where(e => e.Tour.GuideId == GuideSession.LoggedInUser.Id)
                .Select(e => e.StartTime.Year)
                .Distinct()
                .OrderByDescending(y => y);

            foreach (var year in years)
            {
                YearFilterComboBox.Items.Add(year.ToString());
            }

            YearFilterComboBox.SelectedIndex = 0;
        }

        private void ShowTourReviews(object sender, RoutedEventArgs e)
        {
            if (!IsExecutionSelected() || !HasReviews(SelectedExecution))
            {
                return;
            }

            Navigator.Navigate(new TourReviewsView(SelectedExecution));
        }

        private bool IsExecutionSelected()
        {
            if (SelectedExecution == null)
            {
                MessageBox.Show("Please select a tour.");
                return false;
            }
            return true;
        }

        private bool HasReviews(TourExecutionDTO tourExecution)
        {
            var reviews = _reviewRepository.GetByExecutionId(tourExecution.Id);
            if (reviews.Count == 0)
            {
                MessageBox.Show("No reviews for this tour.");
                return false;
            }
            return true;
        }

        private void YearFilterComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (YearFilterComboBox.SelectedItem == null)
                return;

            string selected = YearFilterComboBox.SelectedItem.ToString();

            IEnumerable<TourExecutionDTO> allFinished = _executionRepository
                .GetFinished()
                .Where(e => e.Tour.GuideId == GuideSession.LoggedInUser.Id).Select(e => new TourExecutionDTO(e));

            if (selected != "All Time")
            {
                if (int.TryParse(selected, out int selectedYear))
                {
                    allFinished = allFinished.Where(e => e.StartTime.Year == selectedYear);
                }
            }

            FinishedExecutions = new ObservableCollection<TourExecutionDTO>(
                allFinished.OrderByDescending(e => e.TouristAttendances.Count)
            );

            DataContext = null;
            DataContext = this;
        }

        private void ShowTourStatistics(object sender, RoutedEventArgs e)
        {
            if (!IsExecutionSelected())
                return;

            var statsWindow = new TouristStatsView(SelectedExecution);
            statsWindow.Owner = Window.GetWindow(this);
            statsWindow.ShowDialog();
        }

        private void ListBox_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (SelectedExecution != null)
            {
                Navigator.Navigate(new ExecutionDetailsView(SelectedExecution));
            }
        }

        private void ListBox_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == System.Windows.Input.Key.Enter && SelectedExecution != null)
            {
                Navigator.Navigate(new ExecutionDetailsView(SelectedExecution));
            }
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            string filterText = (sender as TextBox)?.Text.ToLower() ?? "";

            if (string.IsNullOrWhiteSpace(filterText))
            {
                FilteredExecutions.Filter = null;
            }
            else
            {
                FilteredExecutions.Filter = obj =>
                {
                    if (obj is TourExecutionDTO execution)
                    {
                        return execution.Tour.Name.ToLower().Contains(filterText) ||
                               execution.Tour.Location.City.ToLower().Contains(filterText) ||
                               execution.Tour.Location.Country.ToLower().Contains(filterText) ||
                               execution.Tour.Language.EnglishName.Split('(')[0].Trim().ToLower().Contains(filterText);
                    }
                    return false;
                };
            }

            FilteredExecutions.Refresh();
        }
    }
}
