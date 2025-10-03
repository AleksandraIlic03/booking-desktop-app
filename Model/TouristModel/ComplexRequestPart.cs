using System;
using BookingApp.Serializer;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.Model.TouristModel
{
    public class ComplexRequestPart : ISerializable
    {
        public int Id { get; set; }
        public Location Location { get; set; }
        public string Description { get; set; }
        public CultureInfo Language { get; set; }
        public int Capacity { get; set; }
        public DateTime StartDateRange { get; set; }
        public DateTime EndDateRange { get; set; }
        public TourRequestStatus Status { get; set; }
        public TimeSpan? Duration { get; set; }
        public DateTime? StartTime { get; set; }
        public int? GuideId { get; set; }

        public ComplexRequestPart() { }
        public ComplexRequestPart(int id, Location location, string description, CultureInfo language, int capacity, DateTime startDateRange, DateTime endDateRange, TourRequestStatus status)
        {
            Id = id;
            Location = location;
            Description = description;
            Language = language;
            Capacity = capacity;
            StartDateRange = startDateRange;
            EndDateRange = endDateRange;
            Status = status;
        }

        public string[] ToCSV()
        {
            string[] csvValues =
                {
                    Id.ToString(),
                    $"{Location.City}^{Location.Country}",
                    Description,
                    Language.Name,
                    Capacity.ToString(),
                    StartDateRange.ToString("dd.MM.yyyy HH:mm"),
                    EndDateRange.ToString("dd.MM.yyyy HH:mm"),
                    Status.ToString(),
                    Duration.HasValue ? Duration.Value.ToString() : "",
                    StartTime.HasValue ? StartTime.Value.ToString("dd.MM.yyyy HH:mm") : "",
                    GuideId.HasValue ? GuideId.Value.ToString() : ""
                };
            return csvValues;
        }

        public void FromCSV(string[] values)
        {
            Id = Convert.ToInt32(values[0]);
            var parts = values[1].Split('^');
            Location = new Location(parts[0], parts[1]);
            Description = values[2];
            Language = CultureInfo.GetCultureInfo(values[3]);
            Capacity = Convert.ToInt32(values[4]);
            StartDateRange = DateTime.ParseExact(values[5], "dd.MM.yyyy HH:mm", System.Globalization.CultureInfo.InvariantCulture);
            EndDateRange = DateTime.ParseExact(values[6], "dd.MM.yyyy HH:mm", System.Globalization.CultureInfo.InvariantCulture);
            Status = Enum.Parse<TourRequestStatus>(values[7]);
            Duration = string.IsNullOrEmpty(values[8]) ? null : TimeSpan.Parse(values[8]);
            StartTime = string.IsNullOrEmpty(values[9]) ? null : DateTime.ParseExact(values[9], "dd.MM.yyyy HH:mm", System.Globalization.CultureInfo.InvariantCulture);
            GuideId = string.IsNullOrEmpty(values[10]) ? null : int.Parse(values[10]);
        }
    }
}
