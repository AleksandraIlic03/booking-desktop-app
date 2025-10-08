using System;
using System.Collections.Generic;
using System.Linq;
using BookingApp.Model.GuestModel;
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
        public List<YearStatistics> GetYearlyStats(int accommodationId)
        {
            var reservations = _reservationRepo.GetAll().Where(r => r.AccommodationId == accommodationId) .ToList();
            return reservations.GroupBy(r => r.StartDate.Year).Select(g => new YearStatistics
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
        public List<MonthStatistics> GetMonthlyStats(int accommodationId, int year)
        {
            var reservations = GetYearReservations(accommodationId, year);
            var monthStats = reservations
                .GroupBy(r => r.StartDate.Month)
                .Select(g => CreateMonthStatistic(g.Key, g.ToList(), accommodationId, year))
                .OrderBy(m => DateTime.ParseExact(m.Month, "MMMM", null).Month)
                .ToList();

            return monthStats;
        }
        private List<Reservation> GetYearReservations(int accommodationId, int year)
        {
            return _reservationRepo.GetAll()
                .Where(r => r.AccommodationId == accommodationId && r.StartDate.Year == year)
                .ToList();
        }
        private MonthStatistics CreateMonthStatistic(int month, List<Reservation> reservations, int accommodationId, int year)
        {
            return new MonthStatistics
            {
                Month = new DateTime(year, month, 1).ToString("MMMM"),
                Reservations = reservations.Count,
                Cancellations = reservations.Count(r => !r.CanChangeDates),
                Reschedulings = _rescheduleRepo.GetAll()
                    .Count(rr => rr.AccommodationId == accommodationId &&
                                 rr.NewStartDate.Year == year &&
                                 rr.NewStartDate.Month == month),
                OccupancyRate = CalculateMonthlyOccupancy(accommodationId, year, month)
            };
        }
        public MonthStatistics GetMostOccupiedMonth(int accommodationId, int year)
        {
            var monthlyStats = GetMonthlyStats(accommodationId, year);
            return monthlyStats.OrderByDescending(m => m.OccupancyRate).FirstOrDefault();
        }
        private double CalculateYearlyOccupancy(int accommodationId, int year)
        {
            var reservations = _reservationRepo.GetAll().Where(r => r.AccommodationId == accommodationId && r.StartDate.Year == year).ToList();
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
            int occupiedDays = CountOccupiedDays(accommodationId, year, month);
            int totalDays = DateTime.DaysInMonth(year, month);
            return totalDays == 0 ? 0 : (double)occupiedDays / totalDays;
        }

        private int CountOccupiedDays(int accommodationId, int year, int month)
        {
            var reservations = _reservationRepo.GetAll()
                .Where(r => r.AccommodationId == accommodationId &&
                            r.StartDate.Year == year &&
                            r.StartDate.Month == month)
                .ToList();

            return reservations
                .SelectMany(r => r.ReservedDates)
                .Where(d => d.Year == year && d.Month == month)
                .Distinct()
                .Count();
        }
    }
}
