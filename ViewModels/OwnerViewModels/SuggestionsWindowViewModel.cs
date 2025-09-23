using System.Collections.ObjectModel;
using System.ComponentModel;

namespace BookingApp.ViewModels
{
    public class LocationSuggestion : INotifyPropertyChanged
    {
        private string _locationName;
        private int _numberOfReservations;
        private double _occupancyPercentage;
        private bool _suggestOpen;

        public string LocationName
        {
            get => _locationName;
            set { _locationName = value; OnPropertyChanged(nameof(LocationName)); }
        }

        public int NumberOfReservations
        {
            get => _numberOfReservations;
            set { _numberOfReservations = value; OnPropertyChanged(nameof(NumberOfReservations)); }
        }

       
        public double OccupancyPercentage
        {
            get => _occupancyPercentage;
            set { _occupancyPercentage = value; OnPropertyChanged(nameof(OccupancyPercentage)); OnPropertyChanged(nameof(OccupancyPercentageText)); }
        }

        public bool SuggestOpen
        {
            get => _suggestOpen;
            set { _suggestOpen = value; OnPropertyChanged(nameof(SuggestOpen)); OnPropertyChanged(nameof(SuggestionText)); }
        }


        public string OccupancyPercentageText => $"{(int)OccupancyPercentage}%";


        public string SuggestionText => SuggestOpen ? "Otvoriti" : " Zatvoriti";

        public string SuggestionTextt => SuggestOpen ? "Predlog: Otvori smeštaj" : " Predlog: Zatvori smeštaj";

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    public class SuggestionsWindowViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<LocationSuggestion> OpenSuggestions { get; set; }
        public ObservableCollection<LocationSuggestion> CloseSuggestions { get; set; }
        public SuggestionsWindowViewModel()
        {
            OpenSuggestions = new ObservableCollection<LocationSuggestion>
        {
            new LocationSuggestion { LocationName = "Beograd - Stari Grad", NumberOfReservations = 120, OccupancyPercentage = 80, SuggestOpen = true },
            new LocationSuggestion { LocationName = "Novi Sad - Centar", NumberOfReservations = 95, OccupancyPercentage = 78, SuggestOpen = true },
            new LocationSuggestion { LocationName = "Subotica - Centar", NumberOfReservations = 50, OccupancyPercentage = 60, SuggestOpen = true },
        };

          
            CloseSuggestions = new ObservableCollection<LocationSuggestion>
        {
            new LocationSuggestion { LocationName = "Niš - Bubanj", NumberOfReservations = 10, OccupancyPercentage = 22, SuggestOpen = false },
            new LocationSuggestion { LocationName = "Kragujevac - Centar", NumberOfReservations = 5, OccupancyPercentage = 15, SuggestOpen = false },
        };
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
