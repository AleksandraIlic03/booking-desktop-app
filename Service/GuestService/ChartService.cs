using BookingApp.Service.OwnerService;
using OxyPlot.Axes;
using OxyPlot;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OxyPlot.Series;
using BookingApp.DTO.OwnerDTO;
using System.Collections.ObjectModel;

namespace BookingApp.Service.GuestService
{
    public class ChartService
    {
        private readonly AccommodationService _accommodationService = new AccommodationService();
        private readonly ReservationService _reservationService = new ReservationService();
        private ObservableCollection<LocationDTO> MostVisitedPlaces = new();
        public PlotModel LoadMostVisitedPlaces()
        {
            var accommodations = _accommodationService.GetAll();
            var reservations = _reservationService.GetAll();

            var mostVisited = accommodations
                .Join(
                    reservations,
                    a => a.Id,
                    r => r.AccommodationId,
                    (a, r) => new { City = a.Location.City, ReservationCount = 1 }
                )
                .GroupBy(x => x.City)
                .Select(g => new { Name = g.Key, Count = g.Sum(x => x.ReservationCount) })
                .OrderByDescending(x => x.Count)
                .Take(12)
                .ToList();

            var plotModel = new PlotModel
            {
                Title = "Top cities by reservations",
                TitleFontSize = 13
            };

            var barSeries = new BarSeries
            {
                Title = "Reservations",
                BarWidth = 8,
                FillColor = OxyColor.FromRgb(23, 104, 83),
            };

            foreach (var place in mostVisited)
            {
                barSeries.Items.Add(new BarItem { Value = place.Count });
            }

            var categoryAxis = new CategoryAxis
            {
                Position = AxisPosition.Left,
                FontSize = 10,
            };

            foreach (var place in mostVisited)
            {
                categoryAxis.Labels.Add(place.Name);
            }

            var valueAxis = new LinearAxis
            {
                Position = AxisPosition.Bottom,
                FontSize = 10,
            };

            plotModel.Series.Add(barSeries);
            plotModel.Axes.Add(categoryAxis);
            plotModel.Axes.Add(valueAxis);


            return plotModel;
        }
    }
}
