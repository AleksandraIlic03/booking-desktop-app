using System;
using System.Collections.Generic;
using System.Linq;
using BookingApp.Model.OwnerModel;
using BookingApp.Repository;
using BookingApp.Repository.GuestRepository;
using BookingApp.Repository.OwnerRepository;

namespace BookingApp.Service
{
    public class StatisticsService
    {
        private readonly ReservationRepository _reservationRepo;
        private readonly RescheduleRequestRepository _rescheduleRepo;

        public StatisticsService(ReservationRepository reservationRepo, RescheduleRequestRepository rescheduleRepo)
        {
            _reservationRepo = reservationRepo;
            _rescheduleRepo = rescheduleRepo;
        }

        // --- GODIŠNJA STATISTIKA ---
        public List<YearStatistics> GetYearlyStats(int accommodationId)
        {
            var reservations = _reservationRepo.GetAll()
                .Where(r => r.AccommodationId == accommodationId)
                .ToList();

            return reservations
                .GroupBy(r => r.StartDate.Year)
                .Select(g => new YearStatistics
                {
                    Year = g.Key,
                    Reservations = g.Count(),
                    Cancellations = g.Count(r => !r.CanChangeDates),
                    Reschedulings = _rescheduleRepo.GetAll().Count(rr =>
                        rr.AccommodationId == accommodationId && rr.NewStartDate.Year == g.Key),
                    OccupancyRate = CalculateYearlyOccupancy(accommodationId, g.Key)
                })
                .OrderBy(y => y.Year)
                .ToList();
        }

        // --- MESEČNA STATISTIKA ---
        public List<MonthStatistics> GetMonthlyStats(int accommodationId, int year)
        {
            var reservations = _reservationRepo.GetAll()
                .Where(r => r.AccommodationId == accommodationId && r.StartDate.Year == year)
                .ToList();

            return reservations
                .GroupBy(r => r.StartDate.Month)
                .Select(g => new MonthStatistics
                {
                    Month = new DateTime(year, g.Key, 1).ToString("MMM"),
                    Reservations = g.Count(),
                    Cancellations = g.Count(r => !r.CanChangeDates),
                    Reschedulings = _rescheduleRepo.GetAll().Count(rr =>
                        rr.AccommodationId == accommodationId &&
                        rr.NewStartDate.Year == year &&
                        rr.NewStartDate.Month == g.Key),
                    OccupancyRate = CalculateMonthlyOccupancy(accommodationId, year, g.Key)
                })
                .OrderBy(m => DateTime.ParseExact(m.Month, "MMM", null).Month)
                .ToList();
        }

        // --- NAJVIŠE ZAUZETA GODINA ---
        public YearStatistics GetMostOccupiedYear(int accommodationId)
        {
            var yearlyStats = GetYearlyStats(accommodationId);
            return yearlyStats.OrderByDescending(y => y.OccupancyRate).FirstOrDefault();
        }

        // --- NAJVIŠE ZAUZET MESEC ---
        public MonthStatistics GetMostOccupiedMonth(int accommodationId, int year)
        {
            var monthlyStats = GetMonthlyStats(accommodationId, year);
            return monthlyStats.OrderByDescending(m => m.OccupancyRate).FirstOrDefault();
        }

        // --- RAČUNANJE ZAUZETOSTI ---
        private double CalculateYearlyOccupancy(int accommodationId, int year)
        {
            var reservations = _reservationRepo.GetAll()
                .Where(r => r.AccommodationId == accommodationId && r.StartDate.Year == year)
                .ToList();

            var occupiedDays = reservations
                .SelectMany(r => r.ReservedDates)
                .Where(d => d.Year == year)
                .Distinct()
                .Count();

            var totalDays = DateTime.IsLeapYear(year) ? 366 : 365;

            return totalDays == 0 ? 0 : (double)occupiedDays / totalDays;
        }

        private double CalculateMonthlyOccupancy(int accommodationId, int year, int month)
        {
            var reservations = _reservationRepo.GetAll()
                .Where(r => r.AccommodationId == accommodationId &&
                            r.StartDate.Year == year &&
                            r.StartDate.Month == month)
                .ToList();

            var occupiedDays = reservations
                .SelectMany(r => r.ReservedDates)
                .Where(d => d.Year == year && d.Month == month)
                .Distinct()
                .Count();

            var totalDays = DateTime.DaysInMonth(year, month);

            return totalDays == 0 ? 0 : (double)occupiedDays / totalDays;
        }
    }

  
}
