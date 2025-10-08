using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;
using BookingApp.Model.OwnerModel;
namespace BookingApp.DTO.OwnerDTO
{
    public class LocationSuggestionDTO : INotifyPropertyChanged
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
            set { _suggestOpen = value; OnPropertyChanged(nameof(SuggestOpen)); OnPropertyChanged(nameof(SuggestionText)); OnPropertyChanged(nameof(SuggestionTextt)); }
        }

        public string OccupancyPercentageText => $"{(int)OccupancyPercentage}%";
        public string SuggestionText => SuggestOpen ? "Otvori" : "Zatvori";
        public string SuggestionTextt => SuggestOpen ? "Predlog: Otvori smeštaj" : "Predlog: Zatvori smeštaj";

        public LocationSuggestionDTO() { }

        public LocationSuggestionDTO(LocationSuggestion m)
        {
            if (m == null) return;
            LocationName = m.LocationName;
            NumberOfReservations = m.NumberOfReservations;
            OccupancyPercentage = m.OccupancyPercentage;
            SuggestOpen = m.SuggestOpen;
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string name) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
