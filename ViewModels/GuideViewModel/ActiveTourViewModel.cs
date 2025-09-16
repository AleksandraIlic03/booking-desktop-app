using BookingApp.DTO.GuideDTO;
using BookingApp.DTO.TouristDTO;
using BookingApp.Model;
using BookingApp.Model.GuideModel;
using BookingApp.Model.TouristModel;
using BookingApp.Repository.GuideRepository;
using BookingApp.Service;
using BookingApp.Utill;
using BookingApp.View;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;

namespace BookingApp.ViewModels.GuideViewModel
{
    public class ActiveTourViewModel
    {
        public ObservableCollection<KeyPointCheckboxDTO> KeyPointCheckboxes { get; set; }
        public ObservableCollection<TouristInfoDTO> Tourists { get; set; }
        public TouristInfoDTO SelectedTourist { get; set; }
        public TourExecutionDTO Execution { get; set; }
        public UserDTO LoggedInUser { get; set; }

        private readonly TourExecutionService _executionService;
        private readonly GuideHomeView _parentWindow;
        private readonly TourExecutionRepository executionRepo;

        public RelayCommand<object> AddTouristCommand { get; }
        public RelayCommand<object> AddAllCommand { get; }
        public RelayCommand<object> RemoveTouristCommand { get; }
        public RelayCommand<object> FinishTourCommand { get; }

        public ActiveTourViewModel(UserDTO user, TourExecutionDTO execution, GuideHomeView parent)
        {
            LoggedInUser = user;
            Execution = execution;
            _parentWindow = parent;

            executionRepo = new TourExecutionRepository();
            var notificationRepo = new Repository.TouristRepository.TouristNotificationRepository();
            _executionService = new TourExecutionService(executionRepo, notificationRepo);

            var executionModel = executionRepo.GetById(execution.Id);

            _executionService.EnsureFirstKeyPointVisited(executionModel);
            KeyPointCheckboxes = _executionService.InitializeKeyPointCheckboxes(
                executionModel,
                finishedEarly => OnLastKeyPointReached(finishedEarly)
            );

            Tourists = new ObservableCollection<TouristInfoDTO>(_executionService.GetUnassignedTourists(executionModel).Select(t => new TouristInfoDTO(t)));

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
                var executionModel = executionRepo.GetById(Execution.Id);
                var message = _executionService.AddTouristToKeyPoint(executionModel, SelectedTourist.ToModel(), lastChecked.ToModel());
                Execution = new TourExecutionDTO(executionModel);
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
                var executionModel = executionRepo.GetById(Execution.Id);
                var message = _executionService.AddAllTouristsToKeyPoint(executionModel, Tourists.Select(t => t.ToModel()), lastChecked.ToModel());
                Execution = new TourExecutionDTO(executionModel);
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
                foreach (var t in _executionService.GetUnassignedTourists(executionRepo.GetById(Execution.Id)))
                    Tourists.Add(new TouristInfoDTO(t));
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
            _executionService.FinishTour(executionRepo.GetById(Execution.Id));

            string message = finishedEarly
                ? "Tour finished early by guide."
                : "You have reached the last key point. Tour finished.";

            MessageBox.Show(message, "Tour Finished", MessageBoxButton.OK, MessageBoxImage.Information);
            _parentWindow.SellectedTab.Content = new TodayToursView(LoggedInUser, _parentWindow);
        }
    }
}
