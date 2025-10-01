using BookingApp.Utill;
using System;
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
        private DateTime? _selectedStartTime;
        public DateTime? SelectedStartTime
        {
            get => _selectedStartTime;
            set { _selectedStartTime = value; OnPropertyChanged(); }
        }

        public ObservableCollection<DateTime> PossibleStartTimes { get; set; }

        public RelayCommand<object> AcceptCommand { get; set; }
        public RelayCommand<object> CloseCommand { get; set; }
        public Action RequestClose { get; set; }
        public event Action FocusListRequested;

        public PossibleDatesViewModel(DateTime startDate, DateTime endDate)
        {
            PossibleStartTimes = new ObservableCollection<DateTime>();
            for (var d = startDate.Date; d <= endDate.Date; d = d.AddDays(1))
            {
                PossibleStartTimes.Add(d.AddHours(12));
            }

            AcceptCommand = new RelayCommand<object>(_ => Accept());
            CloseCommand = new RelayCommand<object>(_ => Close());
        }

        private void Accept()
        {
            if (SelectedStartTime.HasValue)
            {
                RequestClose?.Invoke();
            }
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

        public void FocusListAndSelectFirst()
        {
            FocusListRequested?.Invoke();
        }

        public void ExecuteShortcut(Key key, ModifierKeys modifiers)
        {
            if (key == Key.I && modifiers == ModifierKeys.Control)
            {
                FocusListAndSelectFirst();
            }
        }
    }
}
