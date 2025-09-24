using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Media;
using LiveCharts;
using LiveCharts.Wpf;

namespace BookingApp.ViewModels
{
    public class TopLocation
    {
        public string Name { get; set; }
        public double OccupancyPercent { get; set; }
        public int ReservationsCount { get; set; }
    }

    public class MainDashboardViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged(string name) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

        // Numerički podaci (mock)
        private int _activeAccommodations;
        public int ActiveAccommodations
        {
            get => _activeAccommodations;
            set { _activeAccommodations = value; OnPropertyChanged(nameof(ActiveAccommodations)); }
        }

        private double _monthlyOccupancy; // 0..100 %
        public double MonthlyOccupancy
        {
            get => _monthlyOccupancy;
            set { _monthlyOccupancy = value; OnPropertyChanged(nameof(MonthlyOccupancy)); }
        }

        private int _requestsForReschedule;
        public int RequestsForReschedule
        {
            get => _requestsForReschedule;
            set { _requestsForReschedule = value; OnPropertyChanged(nameof(RequestsForReschedule)); }
        }

        // SeriesCollections za PieChart (donut)
        public SeriesCollection ActiveAccommodationsSeries { get; set; }
        public SeriesCollection OccupancySeries { get; set; }
        public SeriesCollection RequestsSeries { get; set; }

        public SuggestionsWindowViewModel SuggestionsVM { get; set; }
        public ObservableCollection<TopLocation> TopLocations { get; set; }

        public MainDashboardViewModel()
        {
            SuggestionsVM = new SuggestionsWindowViewModel();

            // MOCK podaci
            ActiveAccommodations = 12;
            MonthlyOccupancy = 72;         // 72%
            RequestsForReschedule = 3;     // 3 zahteva

            int maxPossibleAccommodations = 30; // koristi se za donut “ostatak”
            int requestsMax = 10;               // max vrednost za donut “ostatak”

            // Serije
            ActiveAccommodationsSeries = new SeriesCollection
            {
                new PieSeries
                {
                    Values = new ChartValues<double> { ActiveAccommodations },
                    Fill = (Brush)new BrushConverter().ConvertFromString("#659BB9"),
                    StrokeThickness = 0,
                    DataLabels = false
                },
                new PieSeries
                {
                    Values = new ChartValues<double> { Math.Max(0, maxPossibleAccommodations - ActiveAccommodations) },
                    Fill = (Brush)new BrushConverter().ConvertFromString("#ECF0F1"),
                    StrokeThickness = 0,
                    DataLabels = false
                }
            };

            OccupancySeries = new SeriesCollection
            {
                new PieSeries
                {
                    Values = new ChartValues<double> { MonthlyOccupancy },
                    Fill = (Brush)new BrushConverter().ConvertFromString("#4DA6FF"),
                    StrokeThickness = 0,
                    DataLabels = false
                },
                new PieSeries
                {
                    Values = new ChartValues<double> { Math.Max(0, 100 - MonthlyOccupancy) },
                    Fill = (Brush)new BrushConverter().ConvertFromString("#ECF0F1"),
                    StrokeThickness = 0,
                    DataLabels = false
                }
            };

            RequestsSeries = new SeriesCollection
            {
                new PieSeries
                {
                    Values = new ChartValues<double> { RequestsForReschedule },
                    Fill = (Brush)new BrushConverter().ConvertFromString("#E89CAE"),
                    StrokeThickness = 0,
                    DataLabels = false
                },
                new PieSeries
                {
                    Values = new ChartValues<double> { Math.Max(0, requestsMax - RequestsForReschedule) },
                    Fill = (Brush)new BrushConverter().ConvertFromString("#ECF0F1"),
                    StrokeThickness = 0,
                    DataLabels = false
                }
            };

            // Top 3 lokacije (mock)
            TopLocations = new ObservableCollection<TopLocation>
            {
                new TopLocation { Name = "Beograd", OccupancyPercent = 92, ReservationsCount = 240 },
                new TopLocation { Name = "Novi Sad", OccupancyPercent = 88, ReservationsCount = 180 },
                new TopLocation { Name = "Zlatibor", OccupancyPercent = 84, ReservationsCount = 150 }
            };
        }
        public IEnumerable<LocationSuggestion> Top3OpenSuggestions => SuggestionsVM.Top3OpenSuggestions;
        // Sada osvežava postojeće ChartValues umesto da pravi nove
        public void RefreshMockData()
        {
            // promeni vrednosti
            ActiveAccommodations = 14;
            MonthlyOccupancy = 78;
            RequestsForReschedule = 2;


            // ažuriraj postojeće ChartValues (ne kreiraš nove objekte)
            ((ChartValues<double>)ActiveAccommodationsSeries[0].Values)[0] = ActiveAccommodations;
            ((ChartValues<double>)ActiveAccommodationsSeries[1].Values)[0] = 30 - ActiveAccommodations;

            ((ChartValues<double>)OccupancySeries[0].Values)[0] = MonthlyOccupancy;
            ((ChartValues<double>)OccupancySeries[1].Values)[0] = 100 - MonthlyOccupancy;

            ((ChartValues<double>)RequestsSeries[0].Values)[0] = RequestsForReschedule;
            ((ChartValues<double>)RequestsSeries[1].Values)[0] = 10 - RequestsForReschedule;

            // obavesti UI
            OnPropertyChanged(nameof(ActiveAccommodations));
            OnPropertyChanged(nameof(MonthlyOccupancy));
            OnPropertyChanged(nameof(RequestsForReschedule));
        }
    }
}
