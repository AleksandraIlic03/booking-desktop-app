using BookingApp.DTO.GuestDTO;
using BookingApp.Model;
using BookingApp.Model.GuestModel;
using BookingApp.Model.OwnerModel;
using System;
using System.Collections.Generic;
using System.Transactions;

namespace BookingApp.Service.GuestService
{
    public static class ReservationHelper
    {
        private static readonly ReservationService _reservationService = new ReservationService();
        public static bool ValidateDates(ReservationADTO dto, out string error)
        {
            error = null;
            var today = DateTime.Today;
            var start = dto.StartDate;
            var end = dto.EndDate;
            int nights = dto.NumberOfNights;
            if (start == DateTime.MinValue || end == DateTime.MinValue) error = "Select start and end date.";
            else if (nights <= 0) error = "Enter valid nights.";
            else if (start < today || end < today) error = "Date can't be in past.";
            else if (start >= end) error = "Start must be before end.";
            else if (nights < dto.Accommodation.MinReservationDays) error = $"Minimum stay {dto.Accommodation.MinReservationDays} nights.";
            else if (nights > (end - start).Days) error = "Nights can't exceed range.";
            return error == null;
        }
        public static bool ValidateGuests(Accommodation acc, int guests, out string error)
        {
            error = null;
            if (guests < 1) error = "Minimum 1 guest.";
            else if (guests > acc.MaxGuests) error = $"Maximum {acc.MaxGuests} guests allowed.";
            return error == null;
        }
        public static List<DateTime> GetAvailableStartDates(ReservationADTO dto)
        {
            return _reservationService.FindAvailableStartDates(dto.Accommodation, dto.StartDate, dto.EndDate, dto.NumberOfNights);
        }
        public static bool TryMakeReservation(User user, ReservationADTO dto, out string error)
        {
            error = null;
            int nights = dto.NumberOfNights;
            dto.GuestId = user.Id;

            if (!ValidateDates(dto, out error))
                return false;

            if (!ValidateGuests(dto.Accommodation, dto.NumberOfGuests, out error))
                return false;

            return MakeReservation(user.Id, dto);
        }
        public static bool MakeReservation(int userId, ReservationADTO dto)
        {
            return _reservationService.MakeReservation(userId, dto);
        }
        public static List<DateTime> GetAvailableDatesWithExtension(ReservationADTO dto)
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
