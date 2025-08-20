using BookingApp.Model;
using BookingApp.Model.GuideModel;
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
    public partial class FinishedToursView : Page
    {
        public static ObservableCollection<Tour> FinishedTours { get; set; } = new();
        public static ObservableCollection<TourExecution> FinishedExecutions { get; set; } = new();
        public TourExecution SelectedExecution { get; set; }
        public User LoggedInUser { get; set; }

        private GuideHomeView _parentWindow;

        private readonly TourRepository _tourRepository;
        private readonly TourExecutionRepository _executionRepository;
        private readonly TourReviewRepository _reviewRepository;

        public FinishedToursView(User user, GuideHomeView parent)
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
            var userTours = _tourRepository.GetByUser(LoggedInUser);

            var userTourIds = userTours.Select(t => t.Id).ToHashSet();

            FinishedExecutions = new ObservableCollection<TourExecution>(
                _executionRepository
                    .GetFinished()
                    .Where(e => userTourIds.Contains(e.Tour.Id)).OrderByDescending(e => e.TouristAttendances.Count)
            );

            FinishedTours = new ObservableCollection<Tour>(userTours.Where(t => FinishedExecutions.Any(e => e.Tour.Id == t.Id)));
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

            var reviews = _reviewRepository.GetByExecutionId(SelectedExecution.Id);

            _parentWindow.SellectedTab.Content = new TourReviewsView(reviews);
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

        private bool HasReviews(TourExecution tourExecution)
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

            IEnumerable<TourExecution> allFinished = _executionRepository
                .GetFinished()
                .Where(e => e.Tour.GuideId == LoggedInUser.Id);

            if (selected != "All Time")
            {
                if (int.TryParse(selected, out int selectedYear))
                {
                    allFinished = allFinished.Where(e => e.StartTime.Year == selectedYear);
                }
            }

            FinishedExecutions = new ObservableCollection<TourExecution>(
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
