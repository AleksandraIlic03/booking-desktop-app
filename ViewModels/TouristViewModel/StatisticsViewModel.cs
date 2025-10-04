using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.ViewModels.TouristViewModel
{
    public class StatisticsViewModel
    {
        public StatisticsViewModel()
        {
            // Dummy data
            ApprovedVsRejected = new ISeries[]
            {
            new PieSeries<double> { Values = new double[] { 70 }, Name = "Approved" },
            new PieSeries<double> { Values = new double[] { 30 }, Name = "Rejected" }
            };

            RequestsByLanguage = new ISeries[]
            {
            new ColumnSeries<int> { Values = new[] { 10, 20, 15 }, Name = "Requests" }
            };
            Languages = new[] { "English", "German", "French" };

            RequestsByLocation = new ISeries[]
            {
            new ColumnSeries<int> { Values = new[] { 12, 18, 25 }, Name = "Requests" }
            };
            Locations = new[] { "Paris", "Rome", "Berlin" };

            AveragePeopleYear = 4.5;
            AveragePeopleAllTime = 3.8;
        }

        public ISeries[] ApprovedVsRejected { get; set; }

        public ISeries[] RequestsByLanguage { get; set; }
        public string[] Languages { get; set; }

        public ISeries[] RequestsByLocation { get; set; }
        public string[] Locations { get; set; }

        public double AveragePeopleYear { get; set; }
        public double AveragePeopleAllTime { get; set; }
    }
}
