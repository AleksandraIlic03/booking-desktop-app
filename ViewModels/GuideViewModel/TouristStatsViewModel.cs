using BookingApp.DTO.GuideDTO;
using System;
using System.ComponentModel;

namespace BookingApp.ViewModels
{
    public class TouristStatsViewModel : INotifyPropertyChanged
    {
        private TourExecutionDTO _execution;
        public TourExecutionDTO Execution
        {
            get => _execution;
            set { _execution = value; OnPropertyChanged(nameof(Execution)); CalculateStats(); }
        }

        private int _under18;
        public int Under18
        {
            get => _under18;
            set { _under18 = value; OnPropertyChanged(nameof(Under18)); }
        }

        private int _between18And50;
        public int Between18And50
        {
            get => _between18And50;
            set { _between18And50 = value; OnPropertyChanged(nameof(Between18And50)); }
        }

        private int _over50;
        public int Over50
        {
            get => _over50;
            set { _over50 = value; OnPropertyChanged(nameof(Over50)); }
        }

        public TouristStatsViewModel(TourExecutionDTO execution)
        {
            Execution = execution;
        }

        private void CalculateStats()
        {
            Under18 = 0;
            Between18And50 = 0;
            Over50 = 0;

            if (Execution?.TouristAttendances == null) return;

            foreach (var attendance in Execution.TouristAttendances)
            {
                int age = Convert.ToInt32(attendance.Tourist.Age);
                if (age < 18) Under18++;
                else if (age <= 50) Between18And50++;
                else Over50++;
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
