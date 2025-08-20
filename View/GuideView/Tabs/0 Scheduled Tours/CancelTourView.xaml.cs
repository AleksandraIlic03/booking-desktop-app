using BookingApp.Model.GuideModel;
using BookingApp.Repository.GuideRepository;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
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
    public partial class CancelTourView : Window, INotifyPropertyChanged
    {
        private readonly Tour _tour;
        private readonly TourRepository _repository;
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

        public CancelTourView(Tour tour)
        {
            InitializeComponent();
            DataContext = this;

            _tour = tour;
            _repository = new TourRepository();

            LoadCancellableStartTimes();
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
                MessageBox.Show("There are no appointments that can be cancelled. Only appointments 48+ hours away can be cancelled.",
                    "No Cancellable Appointments", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void CancelSelected_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedStartTime == default(DateTime))
            {
                MessageBox.Show("Please select an appointment to cancel.", "No Selection",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            bool isLastStartTime = _tour.StartTimes.Count == 1;

            string confirmationMessage;
            if (isLastStartTime)
            {
                confirmationMessage = $"This is the last appointment for this tour. Cancelling it will delete the entire tour.\n\n" +
                                    $"Are you sure you want to cancel the appointment on {SelectedStartTime:dd/MM/yyyy - HH:mm} and delete the tour?";
            }
            else
            {
                confirmationMessage = $"Are you sure you want to cancel the appointment on {SelectedStartTime:dd/MM/yyyy - HH:mm}?";
            }

            var result = MessageBox.Show(confirmationMessage, "Confirm Cancellation",
                MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    if (isLastStartTime)
                    {
                        _repository.Delete(_tour);

                        MessageBox.Show("Tour deleted successfully since it had no remaining appointments!",
                            "Tour Deleted", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    else
                    {
                        _tour.StartTimes.Remove(SelectedStartTime);

                        _repository.Update(_tour);

                        MessageBox.Show("Appointment cancelled successfully!", "Success",
                            MessageBoxButton.OK, MessageBoxImage.Information);
                    }

                    CancellableStartTimes.Remove(SelectedStartTime);

                    SelectedStartTime = default(DateTime);

                    if (!CancellableStartTimes.Any())
                    {
                        if (!isLastStartTime)
                        {
                            MessageBox.Show("No more appointments available for cancellation.",
                                "No More Appointments", MessageBoxButton.OK, MessageBoxImage.Information);
                        }
                        Close();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error cancelling appointment: {ex.Message}", "Error",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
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
