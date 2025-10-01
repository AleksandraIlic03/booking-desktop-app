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
using BookingApp.Repository.GuestRepository;
using BookingApp.Repository;
using OxyPlot.Legends;

namespace BookingApp.Service.GuestService
{
    public class ChartService
    {
        private readonly AccommodationService _accommodationService = new AccommodationService();
        private readonly ForumService _forumService = new ForumService();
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
                Title = "Most popular Cities",
                TitleFontSize = 14,
                TitleFontWeight = FontWeights.Bold,
                PlotAreaBorderColor = OxyColors.Transparent
            };

            var barSeries = new BarSeries
            {
                Title = "Reservation",
                BarWidth = 12,
                FillColor = OxyColor.FromRgb(255, 183, 77),
                StrokeThickness = 1,
                StrokeColor = OxyColors.White
            };

            foreach (var place in mostVisited)
            {
                barSeries.Items.Add(new BarItem { Value = place.Count });
            }

            var categoryAxis = new CategoryAxis
            {
                Position = AxisPosition.Left,
                FontSize = 10,
                AxislineStyle = LineStyle.Solid,
                AxislineColor = OxyColors.Black,
                MajorGridlineStyle = LineStyle.None,
            };

            foreach (var place in mostVisited)
            {
                categoryAxis.Labels.Add(place.Name);
            }

            var valueAxis = new LinearAxis
            {
                Position = AxisPosition.Bottom,
                FontSize = 10,
                AxislineStyle = LineStyle.Solid,
                AxislineColor = OxyColors.Black,
                MinimumPadding = 0,
                AbsoluteMinimum = 0,
                MajorGridlineStyle = LineStyle.None
            };

            plotModel.Series.Add(barSeries);
            plotModel.Axes.Add(categoryAxis);
            plotModel.Axes.Add(valueAxis);

            return plotModel;
        }

        public PlotModel LoadMostPopularForums()
        {
            LocationRepository _locationRepository = new LocationRepository();
            var forums = _forumService.GetAll();
            var locations = _locationRepository.GetAll();

            var mostPopularForums = forums
                .Join(
                    locations,
                    f => f.LocationId,
                    l => l.Id,
                    (f, l) => new
                    {
                        City = l.City,
                        Country = l.Country,
                        CommentCount = f.Comments.Count()
                    }
                )
                .GroupBy(f => new { f.City, f.Country })
                .Select(g => new
                {
                    Location = $"{g.Key.City}",
                    Count = g.Sum(x => x.CommentCount)
                })
                .OrderByDescending(x => x.Count)
                .Take(12)
                .ToList();

            var plotModel = new PlotModel
            {
                Title = "Top Forums by Comments",
                TitleFontSize = 14,
                TitleFontWeight = FontWeights.Bold,
                PlotAreaBorderColor = OxyColors.Transparent 
            };

            var barSeries = new BarSeries
            {
                Title = "Comments",
                BarWidth = 12,
                FillColor = OxyColor.FromRgb(255, 183, 77),
                StrokeThickness = 1,
                StrokeColor = OxyColors.White
            };

            foreach (var forum in mostPopularForums)
            {
                barSeries.Items.Add(new BarItem { Value = forum.Count });
            }

            var categoryAxis = new CategoryAxis
            {
                Position = AxisPosition.Left,
                FontSize = 10,
                AxislineStyle = LineStyle.Solid, 
                AxislineColor = OxyColors.Black,
                MajorGridlineStyle = LineStyle.None, 
            };

            foreach (var forum in mostPopularForums)
            {
                categoryAxis.Labels.Add(forum.Location);
            }

            var valueAxis = new LinearAxis
            {
                Position = AxisPosition.Bottom,
                FontSize = 10,
                AxislineStyle = LineStyle.Solid, 
                AxislineColor = OxyColors.Black,
                MinimumPadding = 0,
                AbsoluteMinimum = 0,
                MajorGridlineStyle = LineStyle.None 
            };

            plotModel.Series.Add(barSeries);
            plotModel.Axes.Add(categoryAxis);
            plotModel.Axes.Add(valueAxis);

            return plotModel;
        }

    }
}
