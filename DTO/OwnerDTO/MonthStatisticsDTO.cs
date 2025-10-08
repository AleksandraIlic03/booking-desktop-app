using BookingApp.Model.OwnerModel;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.DTO.OwnerDTO
{
    public class MonthStatisticsDTO : INotifyPropertyChanged
    {
        private string _month;
        private int _reservations;
        private int _cancellations;
        private int _reschedulings;
        private double _occupancyRate;

        public string Month
        {
            get => _month;
            set { _month = value; OnPropertyChanged(nameof(Month)); }
        }
        public int Reservations
        {
            get => _reservations;
            set { _reservations = value; OnPropertyChanged(nameof(Reservations)); }
        }
        public int Cancellations
        {
            get => _cancellations;
            set { _cancellations = value; OnPropertyChanged(nameof(Cancellations)); }
        }
        public int Reschedulings
        {
            get => _reschedulings;
            set { _reschedulings = value; OnPropertyChanged(nameof(Reschedulings)); }
        }
        public double OccupancyRate
        {
            get => _occupancyRate;
            set { _occupancyRate = value; OnPropertyChanged(nameof(OccupancyRate)); OnPropertyChanged(nameof(OccupancyRateText)); }
        }

        public string OccupancyRateText => $"{OccupancyRate:0.0}%";

        public MonthStatisticsDTO() { }

        public MonthStatisticsDTO(MonthStatistics stat)
        {
            if (stat == null) return;
            Month = stat.Month;
            Reservations = stat.Reservations;
            Cancellations = stat.Cancellations;
            Reschedulings = stat.Reschedulings;
            OccupancyRate = stat.OccupancyRate;
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string name) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
