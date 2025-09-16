using BookingApp.DTO.GuideDTO;
using BookingApp.Model;
using BookingApp.Model.GuideModel;
using BookingApp.Repository.GuideRepository;
using BookingApp.Repository.TouristRepository;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace BookingApp.View
{
    public partial class FinishedToursView : Page
    {
        public static ObservableCollection<TourDTO> FinishedTours { get; set; } = new();
        public static ObservableCollection<TourExecutionDTO> FinishedExecutions { get; set; } = new();
        public TourExecutionDTO SelectedExecution { get; set; }
        public UserDTO LoggedInUser { get; set; }

        private GuideHomeView _parentWindow;

        private readonly TourRepository _tourRepository;
        private readonly TourExecutionRepository _executionRepository;
        private readonly TourReviewRepository _reviewRepository;

        public FinishedToursView(UserDTO user, GuideHomeView parent)
        {
            InitializeComponent();
            DataContext = this;
            LoggedInUser = user;
            _parentWindow = parent;
            _tourRepository = new TourRepository();
            _executionRepository = new TourExecutionRepository();
            _reviewRepository = new TourReviewRepository();

            InitializeFinished();
            InitializeYearFilter();
        }

        private void InitializeFinished()
        {
            var userTours = _tourRepository.GetByUser(LoggedInUser.ToUser());

            var userTourIds = userTours.Select(t => t.Id).ToHashSet();

            FinishedExecutions = new ObservableCollection<TourExecutionDTO>(
                _executionRepository
                    .GetFinished()
                    .Where(e => userTourIds.Contains(e.Tour.Id)).OrderByDescending(e => e.TouristAttendances.Count).Select(e => new TourExecutionDTO(e))
            );

            FinishedTours = new ObservableCollection<TourDTO>(userTours.Where(t => FinishedExecutions.Any(e => e.Tour.Id == t.Id)).Select(t => new TourDTO(t)));
        }

        private void InitializeYearFilter()
        {
            YearFilterComboBox.Items.Add("All Time");

            for (int year = 2025; year >= 2015; year--)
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

            _parentWindow.SellectedTab.Content = new TourReviewsView(SelectedExecution);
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
                .Where(e => e.Tour.GuideId == LoggedInUser.Id).Select(e => new TourExecutionDTO(e));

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

            int under18 = 0, between18And50 = 0, over50 = 0;

            foreach (var attendance in SelectedExecution.TouristAttendances)
            {
                int age = Convert.ToInt32(attendance.Tourist.Age);

                if (age < 18)
                    under18++;
                else if (age <= 50)
                    between18And50++;
                else
                    over50++;
            }

            var statsWindow = new TouristStatsView(under18, between18And50, over50);
            statsWindow.Owner = Window.GetWindow(this);
            statsWindow.ShowDialog();
        }
    }
}
