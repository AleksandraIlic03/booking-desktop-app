using BookingApp.Serializer;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.Model.TouristModel
{
    public enum RequestStatus
    {
        Pending = 0,
        Approved,
        Invalid
    }
    public class SpecialTourRequest : ISerializable
    {
        public int Id { get; set; }
        public Location Destination { get; set; }
        public string Description { get; set; }
        public CultureInfo Language { get; set; }
        public List<TouristInfo> Tourists { get; set; }
        public int NumberOfGuests { get; set; }
        public DateTime EarliestDate { get; set; }
        public DateTime LatestDate { get; set; }
        public RequestStatus Status { get; set; }
        public DateTime TourDate { get; set; }
        public SpecialTourRequest() { }
        public SpecialTourRequest(Location desiredDestination, string description, CultureInfo language, List<TouristInfo> tourists, DateTime earliesDate, DateTime latestDate)
        {
            Destination = desiredDestination;
            Description = description;
            Language = language;
            Tourists = tourists;
            NumberOfGuests = tourists.Count;
            EarliestDate = earliesDate;
            LatestDate = latestDate;
            Status = RequestStatus.Pending;
            TourDate = DateTime.MinValue;
        }

        public string[] ToCSV()
        {
            string[] csvValues =
            {
                Id.ToString(),
                $"{Destination.City}^{Destination.Country}",
                Description,
                Language.Name,
                string.Join(";", Tourists.Select(t => t.ToCSV())),
                NumberOfGuests.ToString(),
                EarliestDate.ToString("yyyy-MM-ddTHH:mm"),
                LatestDate.ToString("yyyy-MM-ddTHH:mm"),
                Status.ToString(),
                TourDate.ToString("yyyy-MM-ddTHH:mm")
            };
            return csvValues;
        }

        public void FromCSV(string[] values)
        {
            Id = Convert.ToInt32(values[0]);
            var locationParts = values[1].Split('^');
            Destination = new Location(locationParts[0], locationParts[1]);
            Description = values[2];
            Language = new CultureInfo(values[3]);
            Tourists = values[4].Split(';')
                .Select(t => TouristInfo.FromCSV(t))
                .ToList();
            NumberOfGuests = Convert.ToInt32(values[5]);
            EarliestDate = DateTime.ParseExact(values[6], "yyyy-MM-ddTHH:mm", System.Globalization.CultureInfo.InvariantCulture);
            LatestDate = DateTime.ParseExact(values[7], "yyyy-MM-ddTHH:mm", System.Globalization.CultureInfo.InvariantCulture);
            Status = Enum.Parse<RequestStatus>(values[8]);
            TourDate = DateTime.ParseExact(values[9], "yyyy-MM-ddTHH:mm", System.Globalization.CultureInfo.InvariantCulture);
        }
    }
}
