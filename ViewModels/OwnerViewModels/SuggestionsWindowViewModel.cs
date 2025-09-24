using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;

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


        public string SuggestionText => SuggestOpen ? "Otvori" : " Zatvori";

        public string SuggestionTextt => SuggestOpen ? "Predlog: Otvori smeštaj" : " Predlog: Zatvori smeštaj";

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    public class SuggestionsWindowViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<LocationSuggestion> OpenSuggestions { get; set; }
        public ObservableCollection<LocationSuggestion> CloseSuggestions { get; set; }

        public IEnumerable<LocationSuggestion> Top3OpenSuggestions => OpenSuggestions.Take(3);
        public SuggestionsWindowViewModel()
        {
            OpenSuggestions = new ObservableCollection<LocationSuggestion>
        {
            new LocationSuggestion { LocationName = "Beograd - Stari Grad", NumberOfReservations = 120, OccupancyPercentage = 80, SuggestOpen = true },
            new LocationSuggestion { LocationName = "Novi Sad - Centar", NumberOfReservations = 95, OccupancyPercentage = 78, SuggestOpen = true },
            new LocationSuggestion { LocationName = "Subotica - Centar", NumberOfReservations = 50, OccupancyPercentage = 60, SuggestOpen = true },
              new LocationSuggestion { LocationName = "Beograd - Dedinje", NumberOfReservations = 150, OccupancyPercentage = 71, SuggestOpen = true },
            new LocationSuggestion { LocationName = "Novi Sad - Podbara", NumberOfReservations = 74, OccupancyPercentage = 75, SuggestOpen = true },
      
        };

          
            CloseSuggestions = new ObservableCollection<LocationSuggestion>
        {
            new LocationSuggestion { LocationName = "Niš - Bubanj", NumberOfReservations = 10, OccupancyPercentage = 22, SuggestOpen = false },
            new LocationSuggestion { LocationName = "Kragujevac - Centar", NumberOfReservations = 5, OccupancyPercentage = 15, SuggestOpen = false },
             new LocationSuggestion { LocationName = "Tara - centar", NumberOfReservations = 11, OccupancyPercentage = 18, SuggestOpen = false },
            new LocationSuggestion { LocationName = "Kopaonik - Centar", NumberOfReservations = 6, OccupancyPercentage = 15, SuggestOpen = false },
             new LocationSuggestion { LocationName = "Valjevo - centar", NumberOfReservations = 2, OccupancyPercentage = 4, SuggestOpen = false },
        };
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
