using BookingApp.DTO.GuideDTO;
using BookingApp.DTO.TouristDTO;
using BookingApp.Model;
using BookingApp.Model.GuideModel;
using BookingApp.Model.TouristModel;
using BookingApp.Repository.GuideRepository;
using BookingApp.Service;
using BookingApp.Service.GuideService;
using BookingApp.Utill;
using BookingApp.View;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace BookingApp.ViewModels.GuideViewModel
{
    public class ActiveTourViewModel : IKeyboardShortcuts
    {
        private int _currentTouristIndex = -1;
        public ObservableCollection<KeyPointCheckboxDTO> KeyPointCheckboxes { get; set; }
        public ObservableCollection<TouristInfoDTO> Tourists { get; set; }
        public TouristInfoDTO SelectedTourist { get; set; }
        public IList<TouristInfoDTO> SelectedTourists { get; set; } = new List<TouristInfoDTO>();
        public TourExecutionDTO Execution { get; set; }

        private readonly TourExecutionService _executionService;
        private readonly TourExecutionRepository executionRepo;

        public RelayCommand<object> AddTouristCommand { get; }
        public RelayCommand<object> AddAllCommand { get; }
        public RelayCommand<object> RemoveTouristCommand { get; }
        public RelayCommand<object> FinishTourCommand { get; }

        public event Action FocusTouristsGridRequested;
        public event Action FocusKeyPointsListRequested;

        public ActiveTourViewModel(TourExecutionDTO execution)
        {
            Execution = execution;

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

            if (SelectedTourists != null && SelectedTourists.Any() && lastChecked != null)
            {
                var executionModel = executionRepo.GetById(Execution.Id);

                foreach (var tourist in SelectedTourists)
                {
                    _executionService.AddTouristToKeyPoint(executionModel, tourist.ToModel(), lastChecked.ToModel());
                    Tourists.Remove(tourist);
                }

                Execution = new TourExecutionDTO(executionModel);
                SelectedTourists.Clear();
                MessageBox.Show("Selected tourists added successfully.", "Tourists Added", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
                MessageBox.Show("Please select one or more tourists and a key point.");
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
                var executionModel = executionRepo.GetById(Execution.Id);
                Tourists.Clear();
                foreach (var t in _executionService.GetUnassignedTourists(executionModel))
                    Tourists.Add(new TouristInfoDTO(t));
                Execution = new TourExecutionDTO(executionModel);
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
            Navigator.Navigate(new TodayToursView());
        }
        public void CycleTouristSelection()
        {
            if (Tourists == null || Tourists.Count == 0)
                return;

            _currentTouristIndex++;
            if (_currentTouristIndex >= Tourists.Count)
                _currentTouristIndex = 0;

            SelectedTourist = Tourists[_currentTouristIndex];
            SelectedTourists.Clear();
            SelectedTourists.Add(SelectedTourist);

            FocusTouristsGridRequested?.Invoke();
        }
        public void FocusFirstKeyPoint()
        {
            FocusKeyPointsListRequested?.Invoke();
        }
        public void ExecuteShortcut(Key key, ModifierKeys modifiers)
        {
            if ((modifiers & ModifierKeys.Control) == ModifierKeys.Control)
            {
                switch (key)
                {
                    case Key.D:
                        if ((modifiers & ModifierKeys.Shift) == ModifierKeys.Shift)
                            AddAllCommand.Execute(null);
                        else
                            AddTouristCommand.Execute(null);
                        break;
                    case Key.R:
                        RemoveTouristCommand.Execute(null);
                        break;
                    case Key.F:
                        FinishTourCommand.Execute(null);
                        break;
                    case Key.T:
                        CycleTouristSelection();
                        break;
                    case Key.K:
                        FocusFirstKeyPoint();
                        break;
                }
            }
        }
    }
}
