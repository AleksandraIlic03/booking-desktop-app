using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using BookingApp.DTO.OwnerDTO;
using BookingApp.Model.OwnerModel;
using BookingApp.Service;
using LiveCharts;
using LiveCharts.Wpf;

namespace BookingApp.ViewModels.OwnerViewModels
{
    public class YearlyStatisticsViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;
        private readonly StatisticsService _statisticsService;
        private readonly int _accommodationId;
        public ObservableCollection<YearStatisticsDTO> YearlyStats { get; set; }
        public SeriesCollection SeriesCollection { get; set; }
        public string[] Labels { get; set; }
        private int startIndex = 0;
        public ObservableCollection<YearStatisticsDTO> FilteredStats { get; set; }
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
        private string _mostOccupiedYearText;
        public string MostOccupiedYearText
        {
            get => _mostOccupiedYearText;
            set { _mostOccupiedYearText = value; OnPropertyChanged(nameof(MostOccupiedYearText)); }
        }
        private void UpdateMostOccupiedYear()
        {
            var filtered = GetCurrentFilteredYears();

            if (filtered.Any())
            {
                var topYear = filtered.OrderByDescending(y => y.OccupancyRate).First();
                MostOccupiedYearText = topYear.Year.ToString();
            }
            else
            {
                MostOccupiedYearText = "Nema podataka";
            }
        }
        public YearlyStatisticsViewModel(StatisticsService statisticsService, int accommodationId)
        {
            _statisticsService = statisticsService;
            _accommodationId = accommodationId;
            var yearlyStats = _statisticsService.GetYearlyStats(accommodationId); 
            YearlyStats = new ObservableCollection<YearStatisticsDTO>(
                yearlyStats.Select(stat => new YearStatisticsDTO(stat))
            );
            SeriesCollection = new SeriesCollection
            {
                new ColumnSeries { Title="Rezervacije", Values = new ChartValues<int>() },
                new ColumnSeries { Title="Otkazivanja", Values = new ChartValues<int>() },
                new ColumnSeries { Title="Pomeranja", Values = new ChartValues<int>() }
            };
            Labels = new string[] { };
            UpdateMostOccupiedYear();
            UpdateFilteredYearlyStats();
        }
        private void OnPropertyChanged(string name) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        public void NextYears()
        {
            var filtered = GetCurrentFilteredYears().ToList();
            if (startIndex + 5 < filtered.Count)
            {
                startIndex += 5;
                UpdateFilteredYearlyStats(filtered);
            }
        }
        public void PrevYears()
        {
            var filtered = GetCurrentFilteredYears().ToList();
            if (startIndex > 0)
            {
                startIndex -= 5;
                UpdateFilteredYearlyStats(filtered);
            }
        }
        private IEnumerable<YearStatisticsDTO> GetCurrentFilteredYears()
        {
            bool isSingleYear = FilterOption == "Jedna" && YearFrom > 0;
            bool isRangeYear = FilterOption == "Opseg" && YearFrom > 0 && YearTo >= YearFrom;

            IEnumerable<YearStatisticsDTO> filtered = YearlyStats;

            if (isSingleYear)
                filtered = YearlyStats.Where(y => y.Year == YearFrom);
            else if (isRangeYear)
                filtered = YearlyStats.Where(y => y.Year >= YearFrom && y.Year <= YearTo);

            return filtered.OrderBy(y => y.Year);
        }

        private void UpdateFilteredYearlyStats(IEnumerable<YearStatisticsDTO> filtered = null)
        {
            if (filtered == null)
                filtered = GetCurrentFilteredYears();
            var displayList = filtered.Skip(startIndex).Take(5).ToList();
            SeriesCollection[0].Values = new ChartValues<int>(displayList.Select(y => y.Reservations));
            SeriesCollection[1].Values = new ChartValues<int>(displayList.Select(y => y.Cancellations));
            SeriesCollection[2].Values = new ChartValues<int>(displayList.Select(y => y.Reschedulings));
            Labels = displayList.Select(y => y.Year.ToString()).ToArray();
            FilteredStats = new ObservableCollection<YearStatisticsDTO>(displayList);
            OnPropertyChanged(nameof(SeriesCollection));
            OnPropertyChanged(nameof(Labels));
            OnPropertyChanged(nameof(FilteredStats));
            UpdateMostOccupiedYear();
        }
        private void ApplyFilter()
        {
            startIndex = 0;
            UpdateFilteredYearlyStats();
        }
    }
}
