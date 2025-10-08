using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using BookingApp.DTO.OwnerDTO;
using BookingApp.Service;
using LiveCharts;
using LiveCharts.Wpf;

public class MonthlyStatisticsViewModel : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler PropertyChanged;

    private readonly StatisticsService _statisticsService;
    private readonly int _accommodationId;

    public Func<double, string> YFormatter { get; set; }
    public ObservableCollection<MonthStatisticsDTO> MonthlyStats { get; set; }
    public SeriesCollection SeriesCollectionMonthly { get; set; }
    public string[] MonthLabels { get; set; }

    private int startMonthIndex = 0;

    private int _selectedYear;
    public int SelectedYear
    {
        get => _selectedYear;
        set
        {
            _selectedYear = value;
            OnPropertyChanged(nameof(SelectedYear));
            LoadMonthlyStats();
        }
    }

    private string _mostOccupiedMonthText;
    public string MostOccupiedMonthText
    {
        get => _mostOccupiedMonthText;
        set
        {
            _mostOccupiedMonthText = value;
            OnPropertyChanged(nameof(MostOccupiedMonthText));
        }
    }

    public ObservableCollection<int> AvailableYears { get; set; }

    public MonthlyStatisticsViewModel(StatisticsService service, int accommodationId)
    {
        _statisticsService = service;
        _accommodationId = accommodationId;

        YFormatter = value => ((int)value).ToString();

        AvailableYears = new ObservableCollection<int>(
            _statisticsService.GetYearlyStats(accommodationId)
                .Select(y => y.Year)
                .Distinct()
                .OrderBy(y => y)
        );

        SeriesCollectionMonthly = new SeriesCollection
        {
            new ColumnSeries { Title = "Rezervacije", Values = new ChartValues<int>() },
            new ColumnSeries { Title = "Otkazivanja", Values = new ChartValues<int>() },
            new ColumnSeries { Title = "Pomeranja", Values = new ChartValues<int>() }
        };

        if (AvailableYears.Any())
            SelectedYear = AvailableYears.Last();
    }

    private void OnPropertyChanged(string name) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

    private void LoadMonthlyStats()
    {
        if (_selectedYear == 0) return;

        var mostOccupiedMonth = _statisticsService.GetMostOccupiedMonth(_accommodationId, _selectedYear);
        MostOccupiedMonthText = mostOccupiedMonth != null ? mostOccupiedMonth.Month : "Nema podataka";

        var stats = _statisticsService.GetMonthlyStats(_accommodationId, _selectedYear)
            .OrderBy(m => DateTime.ParseExact(m.Month, "MMMM", null).Month)
            .Select(m => new MonthStatisticsDTO(m))   
            .ToList();

        MonthlyStats = new ObservableCollection<MonthStatisticsDTO>(stats);
        startMonthIndex = 0;
        UpdateFilteredMonthlyStats();
    }

    public void NextMonths()
    {
        if (startMonthIndex + 4 < MonthlyStats.Count)
        {
            startMonthIndex += 4;
            UpdateFilteredMonthlyStats();
        }
    }

    public void PrevMonths()
    {
        if (startMonthIndex >= 4)
        {
            startMonthIndex -= 4;
            UpdateFilteredMonthlyStats();
        }
    }

    private void UpdateFilteredMonthlyStats()
    {
        var filtered = MonthlyStats.Skip(startMonthIndex).Take(4).ToList();

        SeriesCollectionMonthly[0].Values = new ChartValues<int>(filtered.Select(m => m.Reservations));
        SeriesCollectionMonthly[1].Values = new ChartValues<int>(filtered.Select(m => m.Cancellations));
        SeriesCollectionMonthly[2].Values = new ChartValues<int>(filtered.Select(m => m.Reschedulings));

        MonthLabels = filtered.Select(m => m.Month).ToArray();

        OnPropertyChanged(nameof(SeriesCollectionMonthly));
        OnPropertyChanged(nameof(MonthLabels));
        OnPropertyChanged(nameof(MonthlyStats));
    }
}
