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

        private GuideHome _parentWindow;

        private readonly TourRepository _tourRepository;
        private readonly TourExecutionRepository _executionRepository;
        private readonly TourReviewRepository _reviewRepository;

        public FinishedToursView(User user, GuideHome parent)
        {
            InitializeComponent();
            DataContext = this;
            LoggedInUser = user;
            _parentWindow = parent;
            _tourRepository = new TourRepository();
            _executionRepository = new TourExecutionRepository();
            _reviewRepository = new TourReviewRepository();

            InitializeFinished();
        }

        private void InitializeFinished()
        {
            var userTours = _tourRepository.GetByUser(LoggedInUser);

            var userTourIds = userTours.Select(t => t.Id).ToHashSet();

            FinishedExecutions = new ObservableCollection<TourExecution>(
                _executionRepository
                    .GetFinished()
                    .Where(e => userTourIds.Contains(e.Tour.Id))
            );

            FinishedTours = new ObservableCollection<Tour>(userTours.Where(t => FinishedExecutions.Any(e => e.Tour.Id == t.Id)));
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
    }
}
