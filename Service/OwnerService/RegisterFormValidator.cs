using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.Service.OwnerService
{
    internal class RegisterFormValidator
    {
        public class AccommodationFormData
        {
            public string Name { get; set; }
            public string City { get; set; }
            public string Country { get; set; }
            public string MaxGuestsText { get; set; }
            public string MinDaysText { get; set; }
            public bool IsApartment { get; set; }
            public bool IsHouse { get; set; }
            public bool IsCabin { get; set; }
        }
        public bool TryValidateAccommodationForm(AccommodationFormData data, out int maxGuests, out int minDays)
        {
            maxGuests = 0;
            minDays = 0;
            if (!AreRequiredFieldsValid(data)) return false;
            if (!int.TryParse(data.MaxGuestsText, out maxGuests) || maxGuests <= 0) return false;
            if (!int.TryParse(data.MinDaysText, out minDays) || minDays <= 0) return false;
            return true;
        }
        private bool AreRequiredFieldsValid(AccommodationFormData data)
        {
            return !string.IsNullOrWhiteSpace(data.Name) &&
                   !string.IsNullOrWhiteSpace(data.City) &&
                   !string.IsNullOrWhiteSpace(data.Country) &&
                   !string.IsNullOrWhiteSpace(data.MaxGuestsText) &&
                   !string.IsNullOrWhiteSpace(data.MinDaysText) &&
                   (data.IsApartment || data.IsHouse || data.IsCabin);
        }
    }
}
