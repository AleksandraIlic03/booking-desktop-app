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

        public IEnumerable<AccommodationDTO> FilterAccommodations(IEnumerable<AccommodationDTO> accommodations, string query)
        {
            if (accommodations == null) return new List<AccommodationDTO>();
            if (string.IsNullOrWhiteSpace(query) || query.ToLower() == "pretraži...") return accommodations;

            query = query.ToLower();
            return accommodations.Where(a =>
                (a.Name?.ToLower() ?? "").Contains(query) ||
                ($"{a.Name} {a.City}".ToLower().Contains(query))
            ).ToList();
        }


    }
}
