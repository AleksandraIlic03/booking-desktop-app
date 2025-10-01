using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.Model.TouristModel
{
    public class ComplexRequestPart
    {
        public int Id { get; set; }
        public Location Location { get; set; }
        public string Description { get; set; }
        public CultureInfo Language { get; set; }
        public int Capacity { get; set; }
        public DateTime StartDateRange { get; set; }
        public DateTime EndDateRange { get; set; }
        public TourRequestStatus Status { get; set; }
        public int ParentRequestId { get; set; }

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
                    ParentRequestId.ToString()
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
            ParentRequestId = Convert.ToInt32(values[8]);
        }
    }
}
