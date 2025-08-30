using BookingApp.DTO.GuestDTO;
using BookingApp.Model.OwnerModel;
using System;
using System.Collections.Generic;

namespace BookingApp.Service.GuestService
{
    public static class ReservationHelper
    {
        private static readonly ReservationService _reservationService = new ReservationService();
        public static bool ValidateDates(AccommodationReservationDTO dto, out string error)
        {
            error = GetDateError(dto);
            return string.IsNullOrEmpty(error);
        }

        private static string GetDateError(AccommodationReservationDTO dto)
        {
            var today = DateTime.Today;
            var start = dto.StartDate;
            var end = dto.EndDate;
            int nights = dto.NumberOfNights;
            var minDays = dto.Accommodation.MinReservationDays;

            return
                AreDatesMinValue(start, end) ? "Select start and end date." :
                AreNightsInvalid(nights) ? "Enter valid nights." :
                AreDatesInPast(start, end, today) ? "Date can't be in past." :
                IsStartAfterEnd(start, end) ? "Start must be before end." :
                AreNightsTooShort(nights, minDays) ? $"Minimum stay {minDays} nights." :
                AreNightsTooLong(nights, start, end) ? "Nights can't exceed range." :
                null;
        }
        private static bool AreDatesMinValue(DateTime start, DateTime end) => start == DateTime.MinValue || end == DateTime.MinValue;
        private static bool AreNightsInvalid(int nights) => nights <= 0;
        private static bool AreDatesInPast(DateTime start, DateTime end, DateTime today) => start < today || end < today;
        private static bool IsStartAfterEnd(DateTime start, DateTime end) => start >= end;
        private static bool AreNightsTooShort(int nights, int minDays) => nights < minDays;
        private static bool AreNightsTooLong(int nights, DateTime start, DateTime end) => nights > (end - start).Days;

        public static bool ValidateGuests(Accommodation acc, int guests, out string error)
        {
            error = null;
            if (guests < 1) error = "Minimum 1 guest.";
            else if (guests > acc.MaxGuests) error = $"Maximum {acc.MaxGuests} guests allowed.";
            return error == null;
        }
        public static List<DateTime> GetAvailableStartDates(AccommodationReservationDTO dto)
        {
            return _reservationService.FindAvailableStartDates(dto);
        }
        public static bool TryMakeReservation(AccommodationReservationDTO dto, out string error)
        {
            error = null;
            int nights = dto.NumberOfNights;

            if (!ValidateDates(dto, out error))
                return false;

            if (!ValidateGuests(dto.Accommodation, dto.NumberOfGuests, out error))
                return false;

            return _reservationService.MakeReservation(dto);
        }

        public static List<DateTime> GetAvailableDatesWithExtension(AccommodationReservationDTO dto)
        {
            var availableDates = GetAvailableStartDates(dto);
            while (availableDates.Count == 0)
            {
                dto.EndDate = dto.EndDate.AddDays(30);
                availableDates = GetAvailableStartDates(dto);
            }
            return availableDates;
        }
    }
}
