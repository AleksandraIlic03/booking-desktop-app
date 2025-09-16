using System;
using System.Collections.Generic;
using System.Linq;
using BookingApp.Serializer;
using System.Text;
using System.Threading.Tasks;
using BookingApp.Model.TouristModel;
using BookingApp.Repository.GuideRepository;

namespace BookingApp.Model.GuideModel
{
    public class TourExecution : ISerializable
    {
        private readonly TourRepository _tourRepository = new TourRepository();
        public int Id { get; set; }
        public int TourId { get; set; }
        public DateTime StartTime { get; set; }
        public List<KeyPoint> VisitedKeyPoints { get; set; } = new();
        public List<TouristAttendance> TouristAttendances { get; set; } = new();
        public List<TouristInfo> Tourists { get; set; } = new();
        public bool IsActive { get; set; }
        public bool IsFinished { get; set; }

        public Tour Tour { get; set; }

        public TourExecution() { }

        public TourExecution(Tour tour, DateTime startTime)
        {
            Tour = tour;
            TourId = Tour.Id;
            StartTime = startTime;
            IsActive = true;
            IsFinished = false;
            VisitedKeyPoints = new List<KeyPoint>();
            TouristAttendances = new List<TouristAttendance>();
            Tourists = new List<TouristInfo>();
        }

        public string[] ToCSV()
        {
            string[] csvValues =
            {
                Id.ToString(),
                Tour.Id.ToString(),
                StartTime.ToString("yyyy-MM-ddTHH:mm"),
                string.Join(";", VisitedKeyPoints.Select(kp => kp.ToCSV())),
                string.Join(";", TouristAttendances.Select(ta => ta.ToCSV())),
                string.Join(";", Tourists.Select(t => t.ToCSV())),
                IsActive.ToString(),
                IsFinished.ToString()
            };
            return csvValues;
        }

        public void FromCSV(string[] values)
        {
            Id = Convert.ToInt32(values[0]);
            TourId = Convert.ToInt32(values[1]);
            Tour = _tourRepository.GetById(Convert.ToInt32(values[1]));
            StartTime = DateTime.ParseExact(values[2], "yyyy-MM-ddTHH:mm", System.Globalization.CultureInfo.InvariantCulture);

            VisitedKeyPoints = string.IsNullOrWhiteSpace(values[3])
                ? new List<KeyPoint>()
                : values[3].Split(';').Select(KeyPoint.FromCSV).ToList();

            TouristAttendances = string.IsNullOrWhiteSpace(values[4])
                ? new List<TouristAttendance>()
                : values[4].Split(';').Select(TouristAttendance.FromCSV).ToList();

            Tourists = string.IsNullOrWhiteSpace(values[5])
                ? new List<TouristInfo>()
                : values[5].Split(';').Select(TouristInfo.FromCSV).ToList();

            IsActive = bool.Parse(values[6]);
            IsFinished = bool.Parse(values[7]);
        }
    }
}
