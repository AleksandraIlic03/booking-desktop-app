using BookingApp.Model;
using BookingApp.Model.GuideModel;
using BookingApp.Model.TouristModel;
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
    public partial class ActiveTourView : Page
    {
        public ObservableCollection<KeyPointCheckbox> KeyPointCheckboxes { get; set; }
        public ObservableCollection<TouristInfo> Tourists { get; set; } = new();

        public Tour SelectedTour { get; set; }
        public TouristInfo SelectedTourist { get; set; }
        public TourExecution Execution { get; set; }
        public User LoggedInUser { get; set; }

        private readonly TourExecutionRepository _executionRepository;

        private readonly TouristNotificationRepository _notificationRepository;

        private GuideHomeView _parentWindow;
        public ActiveTourView(User user, TourExecution execution, Tour selectedTour, GuideHomeView parent)
        {
            InitializeComponent();
            DataContext = this;
            LoggedInUser = user;
            SelectedTour = selectedTour;
            _executionRepository = new TourExecutionRepository();
            _notificationRepository = new TouristNotificationRepository();
            _parentWindow = parent;
            Execution = execution;

            LoadUnassignedTourists();

            InitializeKeyPoints(SelectedTour.KeyPoints);
        }
        private void InitializeKeyPoints(List<KeyPoint> keyPoints)
        {
            if (!Execution.VisitedKeyPoints.Any(vkp => vkp.Order == keyPoints[0].Order))
            {
                Execution.VisitedKeyPoints.Add(keyPoints[0]);
                _executionRepository.Save(Execution);
            }

            KeyPointCheckboxes = new ObservableCollection<KeyPointCheckbox>(keyPoints.Select(kp =>
            {
                var checkbox = new KeyPointCheckbox(kp)
                {
                    IsChecked = Execution.VisitedKeyPoints.Any(vkp => vkp.Order == kp.Order),
                    IsEnabled = false
                };
                return checkbox;
            }));
            var lastCheckedIndex = KeyPointCheckboxes.ToList().FindLastIndex(kp => kp.IsChecked);
            if (lastCheckedIndex + 1 < KeyPointCheckboxes.Count)
                KeyPointCheckboxes[lastCheckedIndex + 1].IsEnabled = true;

            for (int i = 0; i < KeyPointCheckboxes.Count; i++)
            {
                SetupKeyPointCheckbox(KeyPointCheckboxes[i], i);
            }

        }

        private void AddTouristToKP(object sender, RoutedEventArgs e)
        {
            if (SelectedTourist == null)
            {
                MessageBox.Show("Please select a tourist.");
                return;
            }
            var lastChecked = KeyPointCheckboxes.LastOrDefault(kp => kp.IsChecked);
            Execution.TouristAttendances.Add(new TouristAttendance(SelectedTourist, lastChecked.KeyPoint));

            TouristNotification notification = new TouristNotification
            {
                Title = "Tourist added to tour",
                Message = $"Tourist {SelectedTourist.FirstName} {SelectedTourist.LastName} has joined the tour: {SelectedTour.Name} at key point: {lastChecked.KeyPoint.Name}",
                Date = DateTime.Now,
            };

            _notificationRepository.Save(notification);

            MessageBox.Show($"Tourist {SelectedTourist.FirstName} assigned to key point: {lastChecked.KeyPoint.Name}");
            Tourists.Remove(SelectedTourist);

            SelectedTourist = null;

            _executionRepository.Save(Execution);
        }

        private void AddAllToKP(object sender, RoutedEventArgs e)
        {
            if (Tourists.Count == 0)
            {
                MessageBox.Show("There are no tourists to add.");
                return;
            }
            var lastChecked = KeyPointCheckboxes.LastOrDefault(kp => kp.IsChecked);

            foreach (var tourist in Tourists)
            {
                Execution.TouristAttendances.Add(new TouristAttendance(tourist, lastChecked.KeyPoint));
            }

            MessageBox.Show($"{Tourists.Count} tourists assigned to key point: {lastChecked.KeyPoint.Name}");

            var assignedTouristNames = string.Join(", ", Tourists.Select(t => $"{t.FirstName} {t.LastName}"));

            TouristNotification notification = new TouristNotification
            {
                Title = "Tourists added to tour",
                Message = $"Tourists have joined the tour: {SelectedTour.Name} at key point: {lastChecked.KeyPoint.Name}. Tourist names: {assignedTouristNames}",
                Date = DateTime.Now,
            };

            _notificationRepository.Save(notification);

            Tourists.Clear();

            SelectedTourist = null;

            _executionRepository.Save(Execution);
        }

        private void ShowRemoveTourist(object sender, RoutedEventArgs e)
        {
            var lastChecked = KeyPointCheckboxes.LastOrDefault(kp => kp.IsChecked);
            var removeWindow = new RemoveTouristView(Execution, lastChecked.KeyPoint);
            removeWindow.ShowDialog();
            var assignedTouristIds = Execution.TouristAttendances.Select(ta => ta.Tourist.Id).ToHashSet();
            Tourists.Clear();
            foreach (var t in Execution.Tourists.Where(t => !assignedTouristIds.Contains(t.Id)))
            {
                Tourists.Add(t);
            }
        }

        private void FinishTour(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Are you sure you want to finish this tour early?", "Finish Tour",
                            MessageBoxButton.YesNo,
                            MessageBoxImage.Question
            );

            if (result == MessageBoxResult.Yes)
            {
                EndTour();
            }
        }

        private void LoadUnassignedTourists()
        {
            var assignedTouristIds = Execution.TouristAttendances.Select(ta => ta.Tourist.Id).ToHashSet();
            Tourists = new ObservableCollection<TouristInfo>(
                Execution.Tourists.Where(t => !assignedTouristIds.Contains(t.Id))
            );
        }

        private void SetupKeyPointCheckbox(KeyPointCheckbox checkbox, int index)
        {
            checkbox.OnCheckedChanged = (kp) =>
            {
                if (!kp.IsChecked || Execution.VisitedKeyPoints.Any(k => k.Order == kp.KeyPoint.Order))
                    return;

                Execution.VisitedKeyPoints.Add(kp.KeyPoint);
                _executionRepository.Save(Execution);

                checkbox.IsEnabled = false;

                if (index + 1 < KeyPointCheckboxes.Count)
                    KeyPointCheckboxes[index + 1].IsEnabled = true;

                if (index == KeyPointCheckboxes.Count - 1)
                {
                    var result = MessageBox.Show(
                                "You have reached the last key point on the list. Tour is finished.",
                                "Finish Tour");
                    EndTour();
                }
            };
        }

        private void EndTour()
        {
            Execution.IsFinished = true;
            Execution.IsActive = false;
            _executionRepository.Save(Execution);

            _parentWindow.SellectedTab.Content = new TodayToursView(LoggedInUser, _parentWindow);
        }
    }
}
