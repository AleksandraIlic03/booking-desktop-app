using BookingApp.DTO.GuideDTO;
using BookingApp.Repository.GuideRepository;
using BookingApp.Utill;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace BookingApp.ViewModels
{
    public class CancelTourViewModel : INotifyPropertyChanged
    {
        private readonly TourDTO _tour;
        private readonly TourRepository _tourRepository;

        private DateTime _selectedStartTime;

        public ObservableCollection<DateTime> CancellableStartTimes { get; set; }

        public DateTime SelectedStartTime
        {
            get => _selectedStartTime;
            set
            {
                _selectedStartTime = value;
                OnPropertyChanged(nameof(SelectedStartTime));
                CancelCommand.RaiseCanExecuteChanged();
            }
        }

        public RelayCommand<object> CancelCommand { get; }
        public RelayCommand<object> CloseCommand { get; }

        public event PropertyChangedEventHandler PropertyChanged;
        public event Action FocusListRequested;

        public CancelTourViewModel(TourDTO tour, Action closeAction)
        {
            _tour = tour;
            _tourRepository = new TourRepository();

            LoadCancellableStartTimes();

            CancelCommand = new RelayCommand<object>(_ => CancelSelected(), _ => SelectedStartTime != default);
            CloseCommand = new RelayCommand<object>(_ => closeAction?.Invoke());
        }

        private void LoadCancellableStartTimes()
        {
            var now = DateTime.Now;
            var cancellableStartTimes = _tour.StartTimes
                .Where(startTime => (startTime - now).TotalHours >= 48)
                .OrderBy(startTime => startTime)
                .ToList();

            CancellableStartTimes = new ObservableCollection<DateTime>(cancellableStartTimes);

            if (!CancellableStartTimes.Any())
            {
                MessageBox.Show(
                    "There are no appointments that can be cancelled. Only appointments 48+ hours away can be cancelled.",
                    "No Cancellable Appointments",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information
                );
            }
        }

        private void CancelSelected()
        {
            if (SelectedStartTime == default)
            {
                MessageBox.Show("Please select an appointment to cancel.", "No Selection",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            bool isLastStartTime = _tour.StartTimes.Count == 1;

            string message = isLastStartTime
                ? $"This is the last appointment for this tour. Cancelling it will delete the entire tour.\n\n" +
                  $"Are you sure you want to cancel the appointment on {SelectedStartTime:dd/MM/yyyy - HH:mm} and delete the tour?"
                : $"Are you sure you want to cancel the appointment on {SelectedStartTime:dd/MM/yyyy - HH:mm}?";

            var result = MessageBox.Show(message, "Confirm Cancellation", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result != MessageBoxResult.Yes) return;

            try
            {
                if (isLastStartTime)
                {
                    _tourRepository.Delete(_tour.ToModel());
                    MessageBox.Show("Tour deleted successfully since it had no remaining appointments!", "Tour Deleted", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    _tour.StartTimes.Remove(SelectedStartTime);
                    _tourRepository.Update(_tour.ToModel());
                    MessageBox.Show("Appointment cancelled successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                }

                CancellableStartTimes.Remove(SelectedStartTime);
                SelectedStartTime = default;

                if (!CancellableStartTimes.Any())
                {
                    if (!isLastStartTime)
                    {
                        MessageBox.Show("No more appointments available for cancellation.", "No More Appointments", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error cancelling appointment: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        protected void OnPropertyChanged(string propertyName)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

        public void ExecuteShortcut(Key key, ModifierKeys modifiers)
        {
            if (key == Key.I && modifiers == ModifierKeys.Control)
            {
                FocusListRequested?.Invoke();
            }
            else if (key == Key.Delete && modifiers == ModifierKeys.None)
            {
                if (SelectedStartTime != default)
                    CancelCommand.Execute(null);
            }
        }
    }
}
