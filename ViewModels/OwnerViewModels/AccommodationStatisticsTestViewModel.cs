using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Collections.Generic;
using LiveCharts;
using LiveCharts.Wpf;
using System.Windows;
using System;

namespace BookingApp.ViewModels.OwnerViewModels
{
    public class AccommodationStatisticsViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;




        public Visibility IsFilterRangeOrSingleVisible =>
    (FilterOption == "Jedna" || FilterOption == "Opseg") ? Visibility.Visible : Visibility.Collapsed;

        public Visibility IsFilterSingleVisible =>
            FilterOption == "Jedna" ? Visibility.Visible : Visibility.Collapsed;

        public Visibility IsFilterRangeVisible =>
            FilterOption == "Opseg" ? Visibility.Visible : Visibility.Collapsed;


        public ObservableCollection<YearStatistics> YearlyStats { get; set; }
        public SeriesCollection SeriesCollection { get; set; }
        public string[] Labels { get; set; }

        // --- Mesečni podaci ---
        public ObservableCollection<MonthStatistics> MonthlyStats { get; set; }
        public SeriesCollection SeriesCollectionMonthly { get; set; }
        public string[] MonthLabels { get; set; }

        // --- NOVO: Interaktivni 5-godišnji prikaz ---
        private int startIndex = 0;
        public List<string> AllLabels { get; set; } // sve godine
        private List<string> _displayedLabels;
        public List<string> DisplayedLabels
        {
            get => _displayedLabels;
            set { _displayedLabels = value; OnPropertyChanged(nameof(DisplayedLabels)); }
        }

        private int _selectedYearReservations;
        public int SelectedYearReservations
        {
            get => _selectedYearReservations;
            set { _selectedYearReservations = value; OnPropertyChanged(nameof(SelectedYearReservations)); }
        }

        private int _selectedYearCancellations;
        public int SelectedYearCancellations
        {
            get => _selectedYearCancellations;
            set { _selectedYearCancellations = value; OnPropertyChanged(nameof(SelectedYearCancellations)); }
        }

        private int _selectedYearReschedulings;
        public int SelectedYearReschedulings
        {
            get => _selectedYearReschedulings;
            set { _selectedYearReschedulings = value; OnPropertyChanged(nameof(SelectedYearReschedulings)); }
        }

        private int _selectedYear;
        public int SelectedYear
        {
            get => _selectedYear;
            set
            {
                if (_selectedYear != value)
                {
                    _selectedYear = value;
                    OnPropertyChanged(nameof(SelectedYear));
                    UpdateMonthlyChartForYear(_selectedYear); // automatski update grafa
                }
            }
        }
        public string MonthFilterOption { get; set; } = "Sve";
        public string MonthFrom { get; set; }
        public string MonthTo { get; set; }
        public List<string> AvailableMonths { get; } = new List<string>
    {
        "Januar","Februar","Mart","April","Maj","Jun",
        "Jul","Avgust","Septembar","Oktobar","Novembar","Decembar"
    };


        private ObservableCollection<MonthStatistics> _filteredMonthlyStats;
        public ObservableCollection<MonthStatistics> FilteredMonthlyStats
        {
            get => _filteredMonthlyStats;
            set { _filteredMonthlyStats = value; OnPropertyChanged(nameof(FilteredMonthlyStats)); }
        }

        // Pozovi ovu funkciju kada se promeni SelectedYear
        private void UpdateMonthlyStatsForYear(int year)
        {
            // Za sada, uzimamo sve mesece (dummy)
            FilteredMonthlyStats = new ObservableCollection<MonthStatistics>(MonthlyStats);
        }












        private string _selectedYearText;
        public string SelectedYearText
        {
            get => _selectedYearText;
            set
            {
                _selectedYearText = value;
                OnPropertyChanged(nameof(SelectedYearText));

                // Automatski filtriraj predloge
                if (int.TryParse(value, out int year))
                {
                    SelectedYear = year; // vežeš za svoj SelectedYear property ako ga imaš
                }

                FilterAvailableYears(value);
            }
        }

        // Originalna lista svih godina
        public List<int> AllYears { get; set; } = new List<int> { 2017, 2018, 2019, 2020, 2021, 2022, 2023, 2024 };

        // Lista koja se binduje na ComboBox
        private ObservableCollection<int> _availableYears;
        public ObservableCollection<int> AvailableYears
        {
            get => _availableYears;
            set { _availableYears = value; OnPropertyChanged(nameof(AvailableYears)); }
        }

        public ObservableCollection<int> SuggestedYears { get; set; } // filtrirane godine
        public void FilterAvailableYears(string text)
        {
            if (string.IsNullOrEmpty(text))
            {
                AvailableYears = new ObservableCollection<int>(AllYears);
            }
            else
            {
                var filtered = AllYears.Where(y => y.ToString().StartsWith(text)).ToList();
                AvailableYears = new ObservableCollection<int>(filtered);
            }
        }

        private void UpdateMonthlyChartForYear(int year)
        {
            // Za sada koristiš istu dummy listu MonthlyStats, u praksi bi filtrirao po godini
            var months = MonthlyStats;

            SeriesCollectionMonthly[0].Values = new ChartValues<int>(months.Select(m => m.Reservations));
            SeriesCollectionMonthly[1].Values = new ChartValues<int>(months.Select(m => m.Cancellations));
            SeriesCollectionMonthly[2].Values = new ChartValues<int>(months.Select(m => m.Reschedulings));

            MonthLabels = months.Select(m => m.Month).ToArray();
            OnPropertyChanged(nameof(MonthLabels));
        }

        // Opseg za filtriranje
        private int? _yearFrom;
        public int? YearFrom
        {
            get => _yearFrom;
            set { _yearFrom = value; OnPropertyChanged(nameof(YearFrom)); UpdateFilteredStats(); }
        }

        private int? _yearTo;
        public int? YearTo
        {
            get => _yearTo;
            set { _yearTo = value; OnPropertyChanged(nameof(YearTo)); UpdateFilteredStats(); }
        }

        // Lista koja se binduje u UI
        private ObservableCollection<YearStatistics> _filteredStats;
        public ObservableCollection<YearStatistics> FilteredStats
        {
            get => _filteredStats;
            set { _filteredStats = value; OnPropertyChanged(nameof(FilteredStats)); }
        }

        // Opcija prikaza: "Sve", "Jedna", "Opseg"
        private string _filterOption;
        public string FilterOption
        {
            get => _filterOption;
            set { _filterOption = value; OnPropertyChanged(nameof(FilterOption)); UpdateFilteredStats(); }
        }

        private void UpdateFilteredStats()
        {
            if (FilterOption == "Sve")
            {
                FilteredStats = new ObservableCollection<YearStatistics>(YearlyStats);
            }
            else if (FilterOption == "Jedna" && YearFrom.HasValue)
            {
                var stat = YearlyStats.FirstOrDefault(y => y.Year == YearFrom.Value);
                FilteredStats = stat != null ? new ObservableCollection<YearStatistics> { stat } : new ObservableCollection<YearStatistics>();
            }
            else if (FilterOption == "Opseg" && YearFrom.HasValue && YearTo.HasValue)
            {
                FilteredStats = new ObservableCollection<YearStatistics>(
                    YearlyStats.Where(y => y.Year >= YearFrom.Value && y.Year <= YearTo.Value));
            }
            else
            {
                FilteredStats = new ObservableCollection<YearStatistics>();
            }

            UpdateChart();
        }
        private void UpdateChart()
        {
            if (FilteredStats == null || !FilteredStats.Any()) return;

            SeriesCollection[0].Values = new ChartValues<int>(FilteredStats.Select(s => s.Reservations));
            SeriesCollection[1].Values = new ChartValues<int>(FilteredStats.Select(s => s.Cancellations));
            SeriesCollection[2].Values = new ChartValues<int>(FilteredStats.Select(s => s.Reschedulings));

            DisplayedLabels = FilteredStats.Select(s => s.Year.ToString()).ToList();
            Labels = DisplayedLabels.ToArray();
            OnPropertyChanged(nameof(Labels));
            OnPropertyChanged(nameof(DisplayedLabels));
        }


        // Originalne vrednosti za SeriesCollection
        private List<int> reservationsAll;
        private List<int> cancellationsAll;
        private List<int> reschedulingsAll;

        public AccommodationStatisticsViewModel()
        {
            // --- Godišnji podaci (mock) ---
            YearlyStats = new ObservableCollection<YearStatistics>
            {
                new YearStatistics { Year=2017, Reservations=95, Cancellations=10, Reschedulings=8 },
                new YearStatistics { Year=2018, Reservations=150, Cancellations=15, Reschedulings=12 },
                new YearStatistics { Year=2019, Reservations=180, Cancellations=20, Reschedulings=15 },
                new YearStatistics { Year=2020, Reservations=120, Cancellations=8, Reschedulings=6 },
                new YearStatistics { Year=2021, Reservations=95, Cancellations=10, Reschedulings=8 },
                new YearStatistics { Year=2022, Reservations=150, Cancellations=15, Reschedulings=12 },
                new YearStatistics { Year=2023, Reservations=180, Cancellations=20, Reschedulings=15 },
                new YearStatistics { Year=2024, Reservations=120, Cancellations=8, Reschedulings=6 }
            };
            MonthlyStats = new ObservableCollection<MonthStatistics>
            {
                new MonthStatistics { Month="Jan", Reservations=10, Cancellations=1, Reschedulings=0 },
                new MonthStatistics { Month="Feb", Reservations=12, Cancellations=2, Reschedulings=1 },
                new MonthStatistics { Month="Mar", Reservations=15, Cancellations=1, Reschedulings=2 },
                new MonthStatistics { Month="Apr", Reservations=9, Cancellations=0, Reschedulings=1 },
                new MonthStatistics { Month="May", Reservations=20, Cancellations=3, Reschedulings=2 },
                new MonthStatistics { Month="Jun", Reservations=18, Cancellations=1, Reschedulings=1 },
                new MonthStatistics { Month="Jul", Reservations=22, Cancellations=2, Reschedulings=0 },
                new MonthStatistics { Month="Aug", Reservations=25, Cancellations=1, Reschedulings=1 },
                new MonthStatistics { Month="Sep", Reservations=15, Cancellations=0, Reschedulings=0 },
                new MonthStatistics { Month="Oct", Reservations=14, Cancellations=1, Reschedulings=0 },
                new MonthStatistics { Month="Nov", Reservations=11, Cancellations=0, Reschedulings=1 },
                new MonthStatistics { Month="Dec", Reservations=13, Cancellations=2, Reschedulings=1 }
            };
            var initialMonths = MonthlyStats.Take(5).ToList();

            SeriesCollectionMonthly = new SeriesCollection
{
    new ColumnSeries { Title="Rezervacije", Values=new ChartValues<int>(initialMonths.Select(m=>m.Reservations)) },
    new ColumnSeries { Title="Otkazivanja", Values=new ChartValues<int>(initialMonths.Select(m=>m.Cancellations)) },
    new ColumnSeries { Title="Pomeranja", Values=new ChartValues<int>(initialMonths.Select(m=>m.Reschedulings)) }
};

            MonthLabels = initialMonths.Select(m => m.Month).ToArray();
            OnPropertyChanged(nameof(MonthLabels));


            // prikaži samo prvih 5 meseci odmah
            UpdateDisplayedMonths();
            MonthLabels = MonthlyStats.Select(m => m.Month).ToArray();
            reservationsAll = YearlyStats.Select(y => y.Reservations).ToList();
            cancellationsAll = YearlyStats.Select(y => y.Cancellations).ToList();
            reschedulingsAll = YearlyStats.Select(y => y.Reschedulings).ToList();

            AvailableYears = new ObservableCollection<int>(YearlyStats.Select(y => y.Year));
            SelectedYear = AvailableYears.First();
            SeriesCollection = new SeriesCollection
            {
                new ColumnSeries { Title="Rezervacije", Values=new ChartValues<int>(reservationsAll.Take(5)) },
                new ColumnSeries { Title="Otkazivanja", Values=new ChartValues<int>(cancellationsAll.Take(5)) },
                new ColumnSeries { Title="Pomeranja", Values=new ChartValues<int>(reschedulingsAll.Take(5)) }
            };

            Labels = YearlyStats.Select(y => y.Year.ToString()).ToArray();

            // --- Mesečni podaci (mock) ---
            MonthlyStats = new ObservableCollection<MonthStatistics>
            {
                new MonthStatistics { Month="Jan", Reservations=10, Cancellations=1, Reschedulings=0 },
                new MonthStatistics { Month="Feb", Reservations=12, Cancellations=2, Reschedulings=1 },
                new MonthStatistics { Month="Mar", Reservations=15, Cancellations=1, Reschedulings=2 },
                new MonthStatistics { Month="Apr", Reservations=9, Cancellations=0, Reschedulings=1 },
                new MonthStatistics { Month="May", Reservations=20, Cancellations=3, Reschedulings=2 },
                new MonthStatistics { Month="Jun", Reservations=18, Cancellations=1, Reschedulings=1 },
                new MonthStatistics { Month="Jul", Reservations=22, Cancellations=2, Reschedulings=0 },
                new MonthStatistics { Month="Aug", Reservations=25, Cancellations=1, Reschedulings=1 },
                new MonthStatistics { Month="Sep", Reservations=15, Cancellations=0, Reschedulings=0 },
                new MonthStatistics { Month="Oct", Reservations=14, Cancellations=1, Reschedulings=0 },
                new MonthStatistics { Month="Nov", Reservations=11, Cancellations=0, Reschedulings=1 },
                new MonthStatistics { Month="Dec", Reservations=13, Cancellations=2, Reschedulings=1 }
            };

            SeriesCollectionMonthly = new SeriesCollection
            {
                new ColumnSeries { Title="Rezervacije", Values=new ChartValues<int>(MonthlyStats.Select(m=>m.Reservations)) },
                new ColumnSeries { Title="Otkazivanja", Values=new ChartValues<int>(MonthlyStats.Select(m=>m.Cancellations)) },
                new ColumnSeries { Title="Pomeranja", Values=new ChartValues<int>(MonthlyStats.Select(m=>m.Reschedulings)) }
            };

            MonthLabels = MonthlyStats.Select(m => m.Month).ToArray();

            // --- Inicijalizacija za 5-godišnji prikaz ---
            AllLabels = YearlyStats.Select(y => y.Year.ToString()).ToList();
            UpdateDisplayedLabels();
        }

        private void UpdateDisplayedLabels()
        {
            DisplayedLabels = AllLabels.Skip(startIndex).Take(5).ToList();

            SeriesCollection[0].Values = new ChartValues<int>(reservationsAll.Skip(startIndex).Take(5));
            SeriesCollection[1].Values = new ChartValues<int>(cancellationsAll.Skip(startIndex).Take(5));
            SeriesCollection[2].Values = new ChartValues<int>(reschedulingsAll.Skip(startIndex).Take(5));

            Labels = DisplayedLabels.ToArray();
            OnPropertyChanged(nameof(Labels));
        }

        public void NextYears()
        {
            if (startIndex + 5 < AllLabels.Count)
            {
                startIndex += 5;
                UpdateDisplayedLabels();
            }
        }

        public void PrevYears()
        {
            if (startIndex - 5 >= 0)
            {
                startIndex -= 5;
                UpdateDisplayedLabels();
            }
        }

        private void OnPropertyChanged(string name) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));



        private int startMonthIndex = 0;

        private void UpdateDisplayedMonths()
        {
            var displayedMonths = MonthlyStats.Skip(startMonthIndex).Take(5).ToList();

            SeriesCollectionMonthly[0].Values = new ChartValues<int>(displayedMonths.Select(m => m.Reservations));
            SeriesCollectionMonthly[1].Values = new ChartValues<int>(displayedMonths.Select(m => m.Cancellations));
            SeriesCollectionMonthly[2].Values = new ChartValues<int>(displayedMonths.Select(m => m.Reschedulings));

            MonthLabels = displayedMonths.Select(m => m.Month).ToArray();
            OnPropertyChanged(nameof(MonthLabels));
        }


        private string _selectedMonthText;
        public string SelectedMonthText
        {
            get => _selectedMonthText;
            set
            {
                _selectedMonthText = value;
                OnPropertyChanged(nameof(SelectedMonthText));

                // automatski update grafa za selektovani mesec
                if (AvailableMonths.Contains(value))
                {
                    UpdateMonthlyChartForSelectedMonth(value);
                }

                // filtriraj predloge
                FilterAvailableMonths(value);
            }
        }

        // Lista koja se binduje na ComboBox
        private ObservableCollection<string> _availableMonthsCollection;
        public ObservableCollection<string> AvailableMonthsCollection
        {
            get => _availableMonthsCollection;
            set { _availableMonthsCollection = value; OnPropertyChanged(nameof(AvailableMonthsCollection)); }
        }

        // Filter funkcija
        public void FilterAvailableMonths(string text)
        {
            if (string.IsNullOrEmpty(text))
                AvailableMonthsCollection = new ObservableCollection<string>(AvailableMonths);
            else
            {
                var filtered = AvailableMonths
                    .Where(m => m.StartsWith(text, StringComparison.InvariantCultureIgnoreCase))
                    .ToList();
                AvailableMonthsCollection = new ObservableCollection<string>(filtered);
            }
        }

        // Update grafa za selektovani mesec
        private void UpdateMonthlyChartForSelectedMonth(string month)
        {
            var monthStat = MonthlyStats.FirstOrDefault(m => m.Month == month);
            if (monthStat == null) return;

            SeriesCollectionMonthly[0].Values = new ChartValues<int> { monthStat.Reservations };
            SeriesCollectionMonthly[1].Values = new ChartValues<int> { monthStat.Cancellations };
            SeriesCollectionMonthly[2].Values = new ChartValues<int> { monthStat.Reschedulings };

            MonthLabels = new string[] { monthStat.Month };
            OnPropertyChanged(nameof(MonthLabels));
        }



        public void NextMonths()
        {
            if (startMonthIndex + 4 < MonthlyStats.Count) // pomeramo po 4 meseca
            {
                startMonthIndex += 4;
                UpdateDisplayedMonths();
            }
        }

        public void PrevMonths()
        {
            if (startMonthIndex - 4 >= 0)
            {
                startMonthIndex -= 4;
                UpdateDisplayedMonths();
            }
        }







    }

    public class YearStatistics
    {
        public int Year { get; set; }
        public int Reservations { get; set; }
        public int Cancellations { get; set; }
        public int Reschedulings { get; set; }

    }

    public class MonthStatistics
    {
        public string Month { get; set; }
        public int Reservations { get; set; }
        public int Cancellations { get; set; }
        public int Reschedulings { get; set; }
    }



}
