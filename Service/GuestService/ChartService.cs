using BookingApp.Service.OwnerService;
using OxyPlot;
using System.Linq;
using BookingApp.Repository;
using System.Collections.Generic;

namespace BookingApp.Service.GuestService
{
    public class ChartService
    {
        private readonly AccommodationService _accommodationService = new();
        private readonly ForumService _forumService = new();
        private readonly ReservationService _reservationService = new();
        private readonly LocationRepository _locationRepository = new();
        private readonly ChartBuilder _chartBuilder = new();

        public PlotModel LoadMostVisitedPlaces()
        {
            var data = GetMostVisitedPlaces(12);
            return _chartBuilder.BuildBarChart("Most popular Cities", data.Select(d => d.Name).ToList(), data.Select(d => d.Count).ToList());
        }

        public PlotModel LoadMostPopularForums()
        {
            var data = GetMostPopularForums(12);
            return _chartBuilder.BuildBarChart("Top Forums by Comments", data.Select(d => d.Location).ToList(), data.Select(d => d.Count).ToList());
        }

        private List<(string Name, int Count)> GetMostVisitedPlaces(int top)
        {
            var accommodations = _accommodationService.GetAll();
            var reservations = _reservationService.GetAll();

            return accommodations
                .Join(reservations,
                      a => a.Id,
                      r => r.AccommodationId,
                      (a, r) => a.Location.City)
                .GroupBy(city => city)
                .Select(g => (Name: g.Key, Count: g.Count()))
                .OrderByDescending(x => x.Count)
                .Take(top)
                .ToList();
        }

        private List<(string Location, int Count)> GetMostPopularForums(int top)
        {
            var forums = _forumService.GetAll();
            var locations = _locationRepository.GetAll();

            return forums
                .Join(locations,
                      f => f.Location.Id,
                      l => l.Id,
                      (f, l) => new { Location = l.City, CommentCount = f.Comments.Count })
                .GroupBy(f => f.Location)
                .Select(g => (Location: g.Key, Count: g.Sum(x => x.CommentCount)))
                .OrderByDescending(x => x.Count)
                .Take(top)
                .ToList();
        }
    }
}
