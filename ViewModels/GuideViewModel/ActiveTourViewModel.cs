using BookingApp.Model;
using BookingApp.Model.GuideModel;
using BookingApp.Model.TouristModel;
using BookingApp.Services;
using BookingApp.Utill;
using BookingApp.View;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;

namespace BookingApp.ViewModels.GuideViewModel
{
    public class ActiveTourViewModel
    {
        public ObservableCollection<KeyPointCheckbox> KeyPointCheckboxes { get; set; }
        public ObservableCollection<TouristInfo> Tourists { get; set; }
        public TouristInfo SelectedTourist { get; set; }
        public TourExecution Execution { get; set; }
        public User LoggedInUser { get; set; }

        private readonly TourExecutionService _executionService;
        private readonly GuideHomeView _parentWindow;

        public RelayCommand<object> AddTouristCommand { get; }
        public RelayCommand<object> AddAllCommand { get; }
        public RelayCommand<object> RemoveTouristCommand { get; }
        public RelayCommand<object> FinishTourCommand { get; }

        public ActiveTourViewModel(User user, TourExecution execution, GuideHomeView parent)
        {
            LoggedInUser = user;
            Execution = execution;
            _parentWindow = parent;

            var executionRepo = new Repository.GuideRepository.TourExecutionRepository();
            var notificationRepo = new Repository.TouristRepository.TouristNotificationRepository();
            _executionService = new TourExecutionService(executionRepo, notificationRepo);

            _executionService.EnsureFirstKeyPointVisited(Execution);
            KeyPointCheckboxes = _executionService.InitializeKeyPointCheckboxes(Execution, OnLastKeyPointReached);

            Tourists = _executionService.GetUnassignedTourists(Execution);

            AddTouristCommand = new RelayCommand<object>(_ => AddTourist());
            AddAllCommand = new RelayCommand<object>(_ => AddAllTourists());
            RemoveTouristCommand = new RelayCommand<object>(_ => RemoveTourist());
            FinishTourCommand = new RelayCommand<object>(_ => FinishTour());
        }

        private void AddTourist()
        {
            var lastChecked = KeyPointCheckboxes.LastOrDefault(kp => kp.IsChecked)?.KeyPoint;
            if (SelectedTourist != null && lastChecked != null)
            {
                var message = _executionService.AddTouristToKeyPoint(Execution, SelectedTourist, lastChecked);
                Tourists.Remove(SelectedTourist);
                SelectedTourist = null;
                MessageBox.Show(message, "Tourist Added", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
                MessageBox.Show("Please select a tourist or key point.");
        }

        private void AddAllTourists()
        {
            var lastChecked = KeyPointCheckboxes.LastOrDefault(kp => kp.IsChecked)?.KeyPoint;
            if (Tourists.Any() && lastChecked != null)
            {
                var message = _executionService.AddAllTouristsToKeyPoint(Execution, Tourists.ToList(), lastChecked);
                Tourists.Clear();
                SelectedTourist = null;
                MessageBox.Show(message, "Tourists Added", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
                MessageBox.Show("No tourists to add or key point not selected.");
        }

        private void RemoveTourist()
        {
            var lastChecked = KeyPointCheckboxes.LastOrDefault(kp => kp.IsChecked)?.KeyPoint;
            if (lastChecked != null)
            {
                var removeWindow = new RemoveTouristView(Execution, lastChecked);
                removeWindow.ShowDialog();
                Tourists.Clear();
                foreach (var t in _executionService.GetUnassignedTourists(Execution))
                    Tourists.Add(t);
            }
        }

        private void FinishTour()
        {
            var result = MessageBox.Show("Are you sure you want to finish this tour early?", "Finish Tour",
                                         MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
                OnLastKeyPointReached(finishedEarly: true);
        }

        private void OnLastKeyPointReached(bool finishedEarly = false)
        {
            _executionService.FinishTour(Execution);

            string message = finishedEarly
                ? "Tour finished early by guide."
                : "You have reached the last key point. Tour finished.";

            MessageBox.Show(message, "Tour Finished", MessageBoxButton.OK, MessageBoxImage.Information);
            _parentWindow.SellectedTab.Content = new TodayToursView(LoggedInUser, _parentWindow);
        }
    }
}
