using BookingApp.Model.GuideModel;
using BookingApp.Repository;
using BookingApp.Serializer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.Model
{
    public class Tour : ISerializable
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public Location Location { get; set; }
        public string Description { get; set; }
        public CultureInfo Language { get; set; }
        public int Capacity { get; set; }
        public List<KeyPoint> KeyPoints { get; set; }
        public List<DateTime> StartTimes { get; set; }
        public TimeSpan Duration { get; set; }
        public List<string> ImagePaths { get; set; }
        public int GuideId { get; set; }
        public DateTime NextActiveStartTime
        {
            get
            {
                var now = DateTime.Now;
                var _executionRepository = new TourExecutionRepository();
                return StartTimes
                    .Where(dt => !_executionRepository.IsFinished(Id, dt))
                    .OrderBy(dt => dt)
                    .FirstOrDefault();
            }
        }
        
        public Tour() { }
        public Tour(string name, Location location, string description, CultureInfo language, int capacity, List<KeyPoint> keyPoints, List<DateTime> startTimes, TimeSpan duration, List<string> imagePaths, int guideId)
        {
            Name = name;
            Location = location;
            Description = description;
            Language = language;
            Capacity = capacity;
            KeyPoints = keyPoints;
            StartTimes = startTimes;
            Duration = duration;
            ImagePaths = imagePaths;
            GuideId = guideId;
        }

        public string[] ToCSV()
        {
            string[] csvValues =
                {
                    Id.ToString(),
                    Name,
                    $"{Location.City}^{Location.Country}",
                    Description,
                    Language.Name,
                    Capacity.ToString(),
                    string.Join(";", KeyPoints.Select(kp => kp.ToCSV())),
                    string.Join(";", StartTimes.Select(st => st.ToString("dd.MM.yyyy HH:mm"))),
                    Duration.ToString(),
                    string.Join(";", ImagePaths.Select(kp => kp.ToString())),
                    GuideId.ToString()
                };
            return csvValues;
        }

        public void FromCSV(string[] values)
        {
            Id = Convert.ToInt32(values[0]);
            Name = values[1];
            var parts = values[2].Split('^');
            Location = new Location(parts[0], parts[1]);
            Description = values[3];
            Language = CultureInfo.GetCultureInfo(values[4]);
            Capacity = Convert.ToInt32(values[5]);
            KeyPoints = values[6].Split(';').Select(KeyPoint.FromCSV).ToList();
            StartTimes = values[7].Split(';').Select(s => DateTime.ParseExact(s, "dd.MM.yyyy HH:mm", CultureInfo.InvariantCulture)).ToList();
            Duration = TimeSpan.Parse(values[8]);
            ImagePaths = values[9].Split(";").ToList();
            GuideId = Convert.ToInt32(values[10]);
        }

    }
}
