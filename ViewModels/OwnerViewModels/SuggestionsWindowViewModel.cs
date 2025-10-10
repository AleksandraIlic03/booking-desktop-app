using BookingApp.DTO.OwnerDTO;
using BookingApp.Model.GuestModel;
using BookingApp.Model.OwnerModel;
using BookingApp.Repository;
using BookingApp.Repository.GuestRepository;
using BookingApp.Repository.OwnerRepository;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;

namespace BookingApp.ViewModels
{
    public class SuggestionsWindowViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<LocationSuggestionDTO> OpenSuggestions { get; set; } = new();
        public ObservableCollection<LocationSuggestionDTO> CloseSuggestions { get; set; } = new();

        private readonly AccommodationRepository _accommodationRepository;
        private readonly ReservationRepository _reservationRepository;
        private readonly int _ownerId;
        public SuggestionsWindowViewModel(int ownerId)
        {
            _ownerId = ownerId;
            _accommodationRepository = new AccommodationRepository();
            _reservationRepository = new ReservationRepository();
            LoadSuggestions();
        }

        private void LoadSuggestions()
        {
            var accommodations = _accommodationRepository
            .GetAll()
            .Where(a => a.OwnerId == _ownerId) 
            .ToList();
            var allReservations = _reservationRepository.GetAll();
            var fromDate = DateTime.Now.AddDays(-30);

          
            var groupedModels = accommodations
                .Where(a => a.Location != null && !string.IsNullOrWhiteSpace(a.Location.City))
                .GroupBy(a => a.Location.City)
                .Select(g =>
                {
                    var cityReservations = GetReservationsForCity(g, allReservations, fromDate);
                    double occupancy = CalculateOccupancy(cityReservations, accommodations);
                    return new LocationSuggestion
                    {
                        LocationName = g.Key,
                        NumberOfReservations = cityReservations.Count,
                        OccupancyPercentage = occupancy,
                        SuggestOpen = false 
                    };
                })
                .ToList();

            PopulateOpenCloseSuggestions(groupedModels);
        }

        private List<Reservation> GetReservationsForCity(
            IGrouping<string, Accommodation> cityGroup,
            IEnumerable<Reservation> allReservations,
            DateTime fromDate)
        {
            return cityGroup
                .SelectMany(a => allReservations
                    .Where(r => r.AccommodationId == a.Id && r.StartDate >= fromDate))
                .ToList();
        }

        private double CalculateOccupancy(
            IEnumerable<Reservation> reservations,
            IEnumerable<Accommodation> accommodations)
        {
            if (!reservations.Any()) return 0;
            var occupancyList = reservations.Select(r =>
            {
                var acc = accommodations.FirstOrDefault(a => a.Id == r.AccommodationId);
                if (acc == null || acc.MaxGuests == 0) return 0.0;
                return (double)r.NumberOfGuests / acc.MaxGuests;
            });
            return occupancyList.Average() * 100;
        }

        private void PopulateOpenCloseSuggestions(List<LocationSuggestion> grouped)
        {
            if (grouped == null) grouped = new List<LocationSuggestion>();

            var ranked = grouped
                .OrderByDescending(x => x.NumberOfReservations)
                .ThenByDescending(x => x.OccupancyPercentage)
                .ToList();

            var topOpenModels = ranked.Take(3).ToList();
            topOpenModels.ForEach(x => x.SuggestOpen = true);

            var bottomCloseModels = grouped
                .OrderBy(x => x.NumberOfReservations)
                .ThenBy(x => x.OccupancyPercentage)
                .Take(3)
                .ToList();
            bottomCloseModels.ForEach(x => x.SuggestOpen = false);

            OpenSuggestions = new ObservableCollection<LocationSuggestionDTO>(
                topOpenModels.Select(m => new LocationSuggestionDTO(m))
            );

            CloseSuggestions = new ObservableCollection<LocationSuggestionDTO>(
                bottomCloseModels.Select(m => new LocationSuggestionDTO(m))
            );

            OnPropertyChanged(nameof(OpenSuggestions));
            OnPropertyChanged(nameof(CloseSuggestions));
        }

        public IEnumerable<LocationSuggestionDTO> Top3OpenSuggestions
            => OpenSuggestions.OrderByDescending(x => x.NumberOfReservations + x.OccupancyPercentage).Take(3);

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
