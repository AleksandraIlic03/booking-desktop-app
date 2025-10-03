using BookingApp.DTO.TouristDTO;
using BookingApp.Service;
using BookingApp.Utill;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;

namespace BookingApp.ViewModels.GuideViewModel
{
    public class PossibleDatesViewModel : INotifyPropertyChanged
    {
        private readonly List<ComplexRequestPartDTO> _otherAcceptedParts;
        private DateTime? _selectedStartTime;
        private int _durationHours;
        private int _durationMinutes;
        private readonly DateTime _startDate;
        private readonly DateTime _endDate;
        private readonly TourService _service;
        private readonly int _guideId;

        public DateTime? SelectedStartTime
        {
            get => _selectedStartTime;
            set { _selectedStartTime = value; OnPropertyChanged(); }
        }

        public int DurationHours
        {
            get => _durationHours;
            set
            {
                if (_durationHours != value)
                {
                    _durationHours = value;
                    OnPropertyChanged();
                    RefreshAvailableSlots();
                }
            }
        }

        public int DurationMinutes
        {
            get => _durationMinutes;
            set
            {
                if (_durationMinutes != value)
                {
                    _durationMinutes = value;
                    OnPropertyChanged();
                    RefreshAvailableSlots();
                }
            }
        }

        public ObservableCollection<DateTime> PossibleStartTimes { get; set; }

        public RelayCommand<object> AcceptCommand { get; set; }
        public RelayCommand<object> CloseCommand { get; set; }
        public Action RequestClose { get; set; }
        public event Action FocusListRequested;

        public PossibleDatesViewModel(DateTime startDate, DateTime endDate, List<ComplexRequestPartDTO> otherAcceptedParts)
        {
            _startDate = startDate;
            _endDate = endDate;
            _otherAcceptedParts = otherAcceptedParts;

            _service = new TourService();
            PossibleStartTimes = new ObservableCollection<DateTime>();

            DurationHours = 2;
            DurationMinutes = 0;

            AcceptCommand = new RelayCommand<object>(_ => Accept());
            CloseCommand = new RelayCommand<object>(_ => Close());
        }

        private void RefreshAvailableSlots()
        {
            PossibleStartTimes.Clear();

            var duration = TimeSpan.FromHours(DurationHours) + TimeSpan.FromMinutes(DurationMinutes);
            if (duration <= TimeSpan.Zero) return;

            var candidateSlots = _service.GetAvailableSlots(_startDate, _endDate, duration);

            foreach (var slot in candidateSlots)
            {
                bool overlapsOtherPart = _otherAcceptedParts.Any(part =>
                    part.StartTime.HasValue &&
                    part.Duration.HasValue &&
                    slot < part.StartTime.Value.Add(part.Duration.Value) &&
                    part.StartTime.Value < slot.Add(duration)
                );

                if (!overlapsOtherPart)
                    PossibleStartTimes.Add(slot);
            }
        }

        private void Accept()
        {
            if (SelectedStartTime.HasValue)
                RequestClose?.Invoke();
        }

        private void Close()
        {
            var window = Application.Current.Windows
                         .OfType<Window>()
                         .FirstOrDefault(w => w.DataContext == this);
            window?.Close();
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

        public void FocusListAndSelectFirst() => FocusListRequested?.Invoke();
        public void ExecuteShortcut(Key key, ModifierKeys modifiers)
        {
            if (key == Key.I && modifiers == ModifierKeys.Control)
                FocusListAndSelectFirst();
        }
    }
}
