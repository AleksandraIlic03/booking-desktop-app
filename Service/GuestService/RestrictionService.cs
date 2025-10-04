using BookingApp.Model.GuestModel;
using BookingApp.Repository.GuestRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.Service.GuestService
{
    internal class RestrictionService
    {
        private readonly RestrictionRepository _restrictionRepository = new();

        public double CanCancel(Restriction r, DateTime startDate)
        {
            TimeSpan timeUntilStart = startDate - DateTime.Now;
            return timeUntilStart.TotalDays - r.MinimumDaysBeforeStart;
        }

        public Restriction GetRestrictionForAccommodation(int accommodationId)
        {
            var restriction = _restrictionRepository.GetAll()
                                                    .FirstOrDefault(r => r.AccommodationId == accommodationId);

            if (restriction == null)
            {
                restriction = new Restriction
                {
                    AccommodationId = accommodationId,
                    MinimumDaysBeforeStart = 1, 
                };

                _restrictionRepository.Add(restriction);
            }

            return restriction;
        }

    }
}
