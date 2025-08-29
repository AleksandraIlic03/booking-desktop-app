using BookingApp.Model.OwnerModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.Service.OwnerService
{
    internal class AccommodationSearchService
    {

        public IEnumerable<Accommodation> FilterAccommodations(IEnumerable<Accommodation> accommodations, string query)
        {
            if (accommodations == null) return new List<Accommodation>();
            if (string.IsNullOrWhiteSpace(query) || query.ToLower() == "pretraži...")
                return accommodations;

            query = query.ToLower();

            return accommodations.Where(a =>
            {
                string name = a.Name?.ToLower() ?? "";
                string city = a.Location?.City?.ToLower() ?? "";
                string combined = $"{name} {city}";

                return name.Contains(query) || combined.Contains(query);
            }).ToList();
        }

    }
}
