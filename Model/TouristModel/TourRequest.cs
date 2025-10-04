using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using BookingApp.Serializer;

namespace BookingApp.Model.TouristModel
{
    public enum TourRequestStatus
    {
        Pending,
        Accepted,
        Invalid
    }
    public class TourRequest : ISerializable
    {
        public int Id { get; set; }
        public DateTime CreatedAt { get; set; }
        public Location Location { get; set; }
        public string Description { get; set; }
        public CultureInfo Language { get; set; }
        public int Capacity { get; set; }
        public DateTime StartDateRange { get; set; }
        public DateTime EndDateRange { get; set; }
        public TourRequestStatus Status { get; set; }
        public List<TouristInfo> Tourists { get; set; }

        public TourRequest() { }
        public TourRequest(int id, Location location, string description, CultureInfo language, int capacity, DateTime startDateRange, DateTime endDateRange, TourRequestStatus status, List<TouristInfo> tourists)
        {
            Id = id;
            CreatedAt = DateTime.Now;
            Location = location;
            Description = description;
            Language = language;
            Capacity = capacity;
            StartDateRange = startDateRange;
            EndDateRange = endDateRange;
            Status = status;
            Tourists = tourists;
        }

        public string[] ToCSV()
        {
            string[] csvValues =
                {
                    Id.ToString(),
                    CreatedAt.ToString("dd.MM.yyyy HH:mm"),
                    $"{Location.City}^{Location.Country}",
                    Description,
                    Language.Name,
                    Capacity.ToString(),
                    StartDateRange.ToString("dd.MM.yyyy HH:mm"),
                    EndDateRange.ToString("dd.MM.yyyy HH:mm"),
                    Status.ToString(),
                    string.Join(";", Tourists.Select(t => t.ToCSV()))
                };
            return csvValues;
        }

        public void FromCSV(string[] values)
        {
            Id = Convert.ToInt32(values[0]);
            CreatedAt = DateTime.ParseExact(values[1], "dd.MM.yyyy HH:mm", System.Globalization.CultureInfo.InvariantCulture);
            var parts = values[2].Split('^');
            Location = new Location(parts[0], parts[1]);
            Description = values[3];
            Language = CultureInfo.GetCultureInfo(values[4]);
            Capacity = Convert.ToInt32(values[5]);
            StartDateRange = DateTime.ParseExact(values[6], "dd.MM.yyyy HH:mm", System.Globalization.CultureInfo.InvariantCulture);
            EndDateRange = DateTime.ParseExact(values[7], "dd.MM.yyyy HH:mm", System.Globalization.CultureInfo.InvariantCulture);
            Status = Enum.Parse<TourRequestStatus>(values[8]);

            Tourists = string.IsNullOrWhiteSpace(values[9])
                ? new List<TouristInfo>()
                : values[9].Split(';').Select(TouristInfo.FromCSV).ToList();
        }
    }
}
