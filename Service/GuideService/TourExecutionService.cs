using BookingApp.Model;
using BookingApp.Model.GuideModel;
using BookingApp.Model.TouristModel;
using BookingApp.Repository.GuideRepository;
using BookingApp.Repository.TouristRepository;
using BookingApp.View;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;

namespace BookingApp.Services
{
    public class TourExecutionService
    {
        private readonly TourExecutionRepository _executionRepository;
        private readonly TouristNotificationRepository _notificationRepository;

        public TourExecutionService(TourExecutionRepository executionRepository, TouristNotificationRepository notificationRepository)
        {
            _executionRepository = executionRepository;
            _notificationRepository = notificationRepository;
        }

        public string AddTouristToKeyPoint(TourExecution execution, TouristInfo tourist, KeyPoint lastChecked)
        {
            if (tourist == null || lastChecked == null)
                throw new ArgumentNullException("Tourist or KeyPoint cannot be null.");

            execution.TouristAttendances.Add(new TouristAttendance(tourist, lastChecked));
            _executionRepository.Save(execution);

            SendNotification(tourist, execution.Tour, lastChecked);

            return $"Tourist {tourist.FirstName} {tourist.LastName} assigned to key point: {lastChecked.Name}";
        }

        public string AddAllTouristsToKeyPoint(TourExecution execution, IEnumerable<TouristInfo> tourists, KeyPoint lastChecked)
        {
            if (!tourists.Any() || lastChecked == null)
                throw new ArgumentException("No tourists or KeyPoint is null.");

            foreach (var t in tourists)
                execution.TouristAttendances.Add(new TouristAttendance(t, lastChecked));

            _executionRepository.Save(execution);
            SendNotification(tourists.ToList(), execution.Tour, lastChecked);

            return $"{tourists.Count()} tourists assigned to key point: {lastChecked.Name}";
        }

        private void SendNotification(TouristInfo tourist, Tour tour, KeyPoint keyPoint)
        {
            var notification = new TouristNotification
            {
                Title = "Tourist added to tour",
                Message = $"Tourist {tourist.FirstName} {tourist.LastName} joined the tour: {tour.Name} at key point: {keyPoint.Name}",
                Date = DateTime.Now
            };
            _notificationRepository.Save(notification);
        }

        private void SendNotification(List<TouristInfo> tourists, Tour tour, KeyPoint keyPoint)
        {
            var names = string.Join(", ", tourists.Select(t => $"{t.FirstName} {t.LastName}"));
            var notification = new TouristNotification
            {
                Title = "Tourists added to tour",
                Message = $"Tourists joined tour: {tour.Name} at key point: {keyPoint.Name}. Names: {names}",
                Date = DateTime.Now
            };
            _notificationRepository.Save(notification);
        }

        public ObservableCollection<TouristInfo> GetUnassignedTourists(TourExecution execution)
        {
            var assignedIds = execution.TouristAttendances.Select(ta => ta.Tourist.Id).ToHashSet();
            return new ObservableCollection<TouristInfo>(
                execution.Tourists.Where(t => !assignedIds.Contains(t.Id))
            );
        }

        public void EnsureFirstKeyPointVisited(TourExecution execution)
        {
            if (!execution.VisitedKeyPoints.Any(vkp => vkp.Order == execution.Tour.KeyPoints[0].Order))
            {
                execution.VisitedKeyPoints.Add(execution.Tour.KeyPoints[0]);
                _executionRepository.Save(execution);
            }
        }

        public ObservableCollection<KeyPointCheckbox> InitializeKeyPointCheckboxes(TourExecution execution, Action<bool> onLastKeyPointChecked)
        {
            var checkboxes = new ObservableCollection<KeyPointCheckbox>(
                execution.Tour.KeyPoints.Select(kp => new KeyPointCheckbox(kp)
                {
                    IsChecked = execution.VisitedKeyPoints.Any(vkp => vkp.Order == kp.Order),
                    IsEnabled = false
                })
            );

            var lastCheckedIndex = checkboxes.ToList().FindLastIndex(kp => kp.IsChecked);
            if (lastCheckedIndex + 1 < checkboxes.Count)
                checkboxes[lastCheckedIndex + 1].IsEnabled = true;

            for (int i = 0; i < checkboxes.Count; i++)
            {
                SetupCheckbox(checkboxes[i], i, execution, checkboxes, onLastKeyPointChecked);
            }

            return checkboxes;
        }

        private void SetupCheckbox(KeyPointCheckbox checkbox, int index, TourExecution execution,
            ObservableCollection<KeyPointCheckbox> allCheckboxes, Action<bool> onLastKeyPointChecked)
        {
            checkbox.OnCheckedChanged = kp =>
            {
                if (!kp.IsChecked || execution.VisitedKeyPoints.Any(v => v.Order == kp.KeyPoint.Order))
                    return;

                execution.VisitedKeyPoints.Add(kp.KeyPoint);
                _executionRepository.Save(execution);

                checkbox.IsEnabled = false;

                if (index + 1 < allCheckboxes.Count)
                    allCheckboxes[index + 1].IsEnabled = true;

                if (index == allCheckboxes.Count - 1)
                {
                    onLastKeyPointChecked?.Invoke(false);
                }
            };
        }

        public void FinishTour(TourExecution execution)
        {
            execution.IsFinished = true;
            execution.IsActive = false;
            _executionRepository.Save(execution);
        }
    }
}
