using BookingApp.DTO.GuideDTO;
using BookingApp.DTO.TouristDTO;
using BookingApp.Repository.GuideRepository;
using BookingApp.Utill;
using System;
using System.Collections;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;

namespace BookingApp.ViewModels
{
    public class RemoveTouristViewModel : INotifyPropertyChanged
    {
        private int _currentIndex = -1;
        private readonly TourExecutionDTO _execution;
        private readonly KeyPointDTO _lastChecked;
        private readonly TourExecutionRepository _executionRepository;

        public ObservableCollection<TouristInfoDTO> TouristsInKeyPoint { get; set; }

        public RelayCommand<object> RemoveCommand { get; }
        public RelayCommand<object> RemoveAllCommand { get; }
        public RelayCommand<object> CloseCommand { get; }
        public RelayCommand<object> CycleSelectionCommand { get; }

        public RemoveTouristViewModel(TourExecutionDTO execution, KeyPointDTO keyPoint)
        {
            _execution = execution;
            _lastChecked = keyPoint;
            _executionRepository = new TourExecutionRepository();

            TouristsInKeyPoint = new ObservableCollection<TouristInfoDTO>(
                _execution.TouristAttendances
                    .Where(ta => ta.JoinedAt.Order == _lastChecked.Order)
                    .Select(ta => ta.Tourist)
            );

            RemoveCommand = new RelayCommand<object>(RemoveTourists);
            RemoveAllCommand = new RelayCommand<object>(RemoveAllTourists);
            CloseCommand = new RelayCommand<object>(_ => CloseWindow());
            CycleSelectionCommand = new RelayCommand<object>(_ => CycleSelection());
        }

        private void RemoveTourists(object parameter)
        {
            var selectedTourists = (parameter as System.Collections.IList)?
                .Cast<TouristInfoDTO>()
                .ToList();

            if (selectedTourists == null || selectedTourists.Count == 0)
            {
                MessageBox.Show("Please select one or more tourists to remove.");
                return;
            }

            foreach (var tourist in selectedTourists)
            {
                var attendanceToRemove = _execution.TouristAttendances
                    .FirstOrDefault(ta => ta.Tourist.Id == tourist.Id && ta.JoinedAt.Order == _lastChecked.Order);

                if (attendanceToRemove != null)
                {
                    _execution.TouristAttendances.Remove(attendanceToRemove);
                    TouristsInKeyPoint.Remove(tourist);
                }
            }

            _executionRepository.Save(_execution.ToModel());

            CloseWindow();
        }


        private void RemoveAllTourists(object parameter)
        {
            if (TouristsInKeyPoint.Count == 0)
            {
                MessageBox.Show("There are no tourists to remove.");
                return;
            }

            var attendancesToRemove = _execution.TouristAttendances
                .Where(ta => ta.JoinedAt.Order == _lastChecked.Order)
                .ToList();

            foreach (var attendance in attendancesToRemove)
            {
                _execution.TouristAttendances.Remove(attendance);
            }

            TouristsInKeyPoint.Clear();

            _executionRepository.Save(_execution.ToModel());

            CloseWindow();
        }

        private void CycleSelection()
        {
            if (TouristsInKeyPoint == null || TouristsInKeyPoint.Count == 0)
                return;

            _currentIndex++;
            if (_currentIndex >= TouristsInKeyPoint.Count)
                _currentIndex = 0;

            var selected = TouristsInKeyPoint[_currentIndex];
            OnTouristSelected?.Invoke(selected);
        }

        public event Action RequestClose;
        public event Action<TouristInfoDTO> OnTouristSelected;
        private void CloseWindow() => RequestClose?.Invoke();

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
