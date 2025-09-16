using BookingApp.DTO.GuideDTO;
using BookingApp.Repository.GuideRepository;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;

namespace BookingApp.View
{
    public partial class CancelTourView : Window, INotifyPropertyChanged
    {
        private readonly TourDTO Tour;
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
                OnPropertyChanged(nameof(HasSelectedStartTime));
            }
        }

        public bool HasSelectedStartTime => SelectedStartTime != default(DateTime);

        public event PropertyChangedEventHandler PropertyChanged;

        public CancelTourView(TourDTO tour)
        {
            InitializeComponent();
            DataContext = this;

            Tour = tour;
            _tourRepository = new TourRepository();

            LoadCancellableStartTimes();
        }

        private void LoadCancellableStartTimes()
        {
            var now = DateTime.Now;
            var cancellableStartTimes = Tour.StartTimes
                .Where(startTime => (startTime - now).TotalHours >= 48)
                .OrderBy(startTime => startTime)
                .ToList();

            CancellableStartTimes = new ObservableCollection<DateTime>(cancellableStartTimes);

            if (!CancellableStartTimes.Any())
            {
                ShowNoCancellableAppointmentsMessage();
            }
        }

        private void CancelSelected_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateSelection()) return;

            if (ConfirmCancellation())
            {
                ProcessCancellation();
            }
        }

        private bool ValidateSelection()
        {
            if (SelectedStartTime == default(DateTime))
            {
                MessageBox.Show("Please select an appointment to cancel.", "No Selection",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }
            return true;
        }

        private bool ConfirmCancellation()
        {
            string confirmationMessage = BuildConfirmationMessage();

            var result = MessageBox.Show(confirmationMessage, "Confirm Cancellation",
                MessageBoxButton.YesNo, MessageBoxImage.Question);

            return result == MessageBoxResult.Yes;
        }

        private string BuildConfirmationMessage()
        {
            bool isLastStartTime = Tour.StartTimes.Count == 1;

            if (isLastStartTime)
            {
                return $"This is the last appointment for this tour. Cancelling it will delete the entire tour.\n\n" +
                       $"Are you sure you want to cancel the appointment on {SelectedStartTime:dd/MM/yyyy - HH:mm} and delete the tour?";
            }
            else
            {
                return $"Are you sure you want to cancel the appointment on {SelectedStartTime:dd/MM/yyyy - HH:mm}?";
            }
        }

        private void ProcessCancellation()
        {
            try
            {
                bool isLastStartTime = Tour.StartTimes.Count == 1;

                if (isLastStartTime)
                {
                    DeleteEntireTour();
                }
                else
                {
                    CancelSingleAppointment();
                }

                UpdateUI();
                HandlePostCancellationLogic(isLastStartTime);
            }
            catch (Exception ex)
            {
                ShowErrorMessage(ex.Message);
            }
        }

        private void DeleteEntireTour()
        {
            _tourRepository.Delete(Tour.ToModel());
            ShowSuccessMessage("Tour deleted successfully since it had no remaining appointments!", "Tour Deleted");
        }

        private void CancelSingleAppointment()
        {
            Tour.StartTimes.Remove(SelectedStartTime);
            _tourRepository.Update(Tour.ToModel());
            ShowSuccessMessage("Appointment cancelled successfully!", "Success");
        }

        private void UpdateUI()
        {
            CancellableStartTimes.Remove(SelectedStartTime);
            SelectedStartTime = default(DateTime);
        }

        private void HandlePostCancellationLogic(bool wasLastStartTime)
        {
            if (!CancellableStartTimes.Any())
            {
                if (!wasLastStartTime)
                {
                    ShowInfoMessage("No more appointments available for cancellation.", "No More Appointments");
                }
                Close();
            }
        }

        private void ShowNoCancellableAppointmentsMessage()
        {
            ShowInfoMessage("There are no appointments that can be cancelled. Only appointments 48+ hours away can be cancelled.",
                "No Cancellable Appointments");
        }

        private void ShowSuccessMessage(string message, string title)
        {
            MessageBox.Show(message, title, MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void ShowInfoMessage(string message, string title)
        {
            MessageBox.Show(message, title, MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void ShowErrorMessage(string errorMessage)
        {
            MessageBox.Show($"Error cancelling appointment: {errorMessage}", "Error",
                MessageBoxButton.OK, MessageBoxImage.Error);
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}