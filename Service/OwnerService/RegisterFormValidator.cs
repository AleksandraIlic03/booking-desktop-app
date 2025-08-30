using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.Service.OwnerService
{
    internal class RegisterFormValidator
    {
        public bool TryValidateAccommodationForm(string name, string city, string country,
          string maxGuestsText, string minDaysText, bool isApartment, bool isHouse, bool isCabin,
          out int maxGuests, out int minDays)
        {
            maxGuests = 0; minDays = 0;

            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(city) ||
                string.IsNullOrWhiteSpace(country) || string.IsNullOrWhiteSpace(maxGuestsText) ||
                string.IsNullOrWhiteSpace(minDaysText) || !(isApartment || isHouse || isCabin))
                return false;

            if (!int.TryParse(maxGuestsText, out maxGuests) || maxGuests <= 0) return false;
            if (!int.TryParse(minDaysText, out minDays) || minDays <= 0) return false;

            return true;
        }

        public int ParseCancelDeadline(string text)
        {
            return int.TryParse(text, out int days) && days >= 1 ? days : 1;
        }
    }
}