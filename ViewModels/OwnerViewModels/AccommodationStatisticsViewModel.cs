using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using BookingApp.Model.OwnerModel;
using BookingApp.Service;
using LiveCharts;
using LiveCharts.Wpf;

namespace BookingApp.ViewModels.OwnerViewModels
{
    public class AccommodationStatisticsViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        private readonly StatisticsService _statisticsService;
        private readonly int _accommodationId;

        public ObservableCollection<YearStatistics> YearlyStats { get; set; }
        public ObservableCollection<MonthStatistics> MonthlyStats { get; set; }

        public SeriesCollection SeriesCollection { get; set; }
        public SeriesCollection SeriesCollectionMonthly { get; set; }
        public string[] Labels { get; set; }
        public string[] MonthLabels { get; set; }

        private int startIndex = 0;
        private int startMonthIndex = 0;

        public ObservableCollection<YearStatistics> FilteredStats { get; set; }

     
        private string _filterOption = "Sve";
        public string FilterOption
        {
            get => _filterOption;
            set
            {
                _filterOption = value;
                OnPropertyChanged(nameof(FilterOption));
                ApplyFilter();
            }
        }

        private int _yearFrom;
        public int YearFrom
        {
            get => _yearFrom;
            set { _yearFrom = value; OnPropertyChanged(nameof(YearFrom)); ApplyFilter(); }
        }

        private int _yearTo;
        public int YearTo
        {
            get => _yearTo;
            set { _yearTo = value; OnPropertyChanged(nameof(YearTo)); ApplyFilter(); }
        }

        public AccommodationStatisticsViewModel(StatisticsService statisticsService, int accommodationId)
        {
            _statisticsService = statisticsService;
            _accommodationId = accommodationId;

            var yearlyStats = _statisticsService.GetYearlyStats(accommodationId);
            YearlyStats = new ObservableCollection<YearStatistics>(yearlyStats);

            SeriesCollection = new SeriesCollection
            {
                new ColumnSeries { Title="Rezervacije", Values = new ChartValues<int>() },
                new ColumnSeries { Title="Otkazivanja", Values = new ChartValues<int>() },
                new ColumnSeries { Title="Pomeranja", Values = new ChartValues<int>() }
            };

            Labels = new string[] { };

           
            UpdateFilteredYearlyStats();
        }

        private void OnPropertyChanged(string name) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

        public void NextYears()
        {
            if (startIndex + 5 < YearlyStats.Count)
            {
                startIndex++;
                UpdateFilteredYearlyStats();
            }
        }

        public void PrevYears()
        {
            if (startIndex > 0)
            {
                startIndex--;
                UpdateFilteredYearlyStats();
            }
        }

        private void UpdateFilteredYearlyStats()
        {
            var filtered = YearlyStats.Skip(startIndex).Take(5).ToList();

            SeriesCollection[0].Values = new ChartValues<int>(filtered.Select(y => y.Reservations));
            SeriesCollection[1].Values = new ChartValues<int>(filtered.Select(y => y.Cancellations));
            SeriesCollection[2].Values = new ChartValues<int>(filtered.Select(y => y.Reschedulings));

            Labels = filtered.Select(y => y.Year.ToString()).ToArray();

            FilteredStats = new ObservableCollection<YearStatistics>(filtered);

            OnPropertyChanged(nameof(SeriesCollection));
            OnPropertyChanged(nameof(Labels));
            OnPropertyChanged(nameof(FilteredStats));
        }

        private void ApplyFilter()
        {
            IEnumerable<YearStatistics> filtered = YearlyStats;

            if (FilterOption == "Jedna" && YearFrom > 0)
                filtered = filtered.Where(y => y.Year == YearFrom);
            else if (FilterOption == "Opseg" && YearFrom > 0 && YearTo >= YearFrom)
                filtered = filtered.Where(y => y.Year >= YearFrom && y.Year <= YearTo);

            // Resetuj startIndex za novi filter
            startIndex = 0;

            var displayList = filtered.Skip(startIndex).Take(5).ToList();

            SeriesCollection[0].Values = new ChartValues<int>(displayList.Select(y => y.Reservations));
            SeriesCollection[1].Values = new ChartValues<int>(displayList.Select(y => y.Cancellations));
            SeriesCollection[2].Values = new ChartValues<int>(displayList.Select(y => y.Reschedulings));

            Labels = displayList.Select(y => y.Year.ToString()).ToArray();
            FilteredStats = new ObservableCollection<YearStatistics>(displayList);

            OnPropertyChanged(nameof(SeriesCollection));
            OnPropertyChanged(nameof(Labels));
            OnPropertyChanged(nameof(FilteredStats));
        }

       

        public void NextMonths()
        {
            if (startMonthIndex + 12 < MonthlyStats.Count)
            {
                startMonthIndex++;
                UpdateFilteredMonthlyStats();
            }
        }

        public void PrevMonths()
        {
            if (startMonthIndex > 0)
            {
                startMonthIndex--;
                UpdateFilteredMonthlyStats();
            }
        }

        private void UpdateFilteredMonthlyStats()
        {
            var filtered = MonthlyStats.Skip(startMonthIndex).Take(12).ToList();

            SeriesCollectionMonthly[0].Values = new ChartValues<int>(filtered.Select(m => m.Reservations));
            SeriesCollectionMonthly[1].Values = new ChartValues<int>(filtered.Select(m => m.Cancellations));
            SeriesCollectionMonthly[2].Values = new ChartValues<int>(filtered.Select(m => m.Reschedulings));

            MonthLabels = filtered.Select(m => m.Month).ToArray();

            OnPropertyChanged(nameof(SeriesCollectionMonthly));
            OnPropertyChanged(nameof(MonthLabels));
        }


    }
}
