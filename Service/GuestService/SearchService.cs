using BookingApp.DTO.GuestDTO;
using BookingApp.Model.OwnerModel;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BookingApp.Service.GuestService
{
    internal class SearchService
    {
        ReservationService _reservationService = new ReservationService();
        public IEnumerable<Accommodation> SearchAA(IEnumerable<Accommodation> accommodations, SearchParametersDTO parameters)
        {
            return accommodations
                .Where(a => MatchesGuests(a, parameters.Guests))
                .Where(a => MatchesDays(a, parameters.Days))
                .Where(a => HasAvailableTerm(a, parameters));
        }
        private bool HasAvailableTerm(Accommodation a, SearchParametersDTO parameters)
        {
            int stayLength = parameters.Days;
            if (stayLength < a.MinReservationDays)
                return false;

            DateTime searchStart = parameters.StartDate == default ? DateTime.Today : parameters.StartDate;
            DateTime searchEnd = parameters.EndDate == default ? DateTime.Today.AddDays(30) : parameters.EndDate;

            return _reservationService.HasAvailableTerm(a.Id, searchStart, searchEnd, stayLength);
        }
        public IEnumerable<Accommodation> Search(IEnumerable<Accommodation> accommodations, SearchParametersDTO parameters)
        {
            return accommodations
                .Where(a => Matches(x => x.Name, a, parameters.Name))
                .Where(a => Matches(x => x.Location?.City, a, parameters.City))
                .Where(a => Matches(x => x.Location?.Country, a, parameters.Country))
                .Where(a => Matches(x => x.Type?.Name, a, parameters.Type))
                .Where(a => MatchesGuests(a, parameters.Guests))
                .Where(a => MatchesDays(a, parameters.Days));
        }
        private bool MatchesGuests(Accommodation a, int guests) =>
            guests == 0 || guests <= a.MaxGuests;
        private bool MatchesDays(Accommodation a, int days) =>
            days == 0 || days >= a.MinReservationDays;
        private bool Matches<T>(Func<Accommodation, T> selector, Accommodation a, T value)
        {
            if (EqualityComparer<T>.Default.Equals(value, default))
                return true;

            var selected = selector(a);
            if (typeof(T) == typeof(string))
            {
                string SafeToLower(string s) => s?.ToLower() ?? "";
                return string.IsNullOrEmpty(SafeToLower(value as string))
                       || SafeToLower(selected as string).Contains(SafeToLower(value as string));
            }

            return EqualityComparer<T>.Default.Equals(selected, value);
        }
    }
}
