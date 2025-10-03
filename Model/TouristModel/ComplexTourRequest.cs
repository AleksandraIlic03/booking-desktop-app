using System;
using System.Collections.Generic;
using System.Linq;
using BookingApp.Serializer;

namespace BookingApp.Model.TouristModel
{
    public class ComplexTourRequest : ISerializable
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public DateTime CreatedAt { get; set; }
        public List<TouristInfo> Tourists { get; set; }
        public List<int> PartIds { get; set; }
        public TourRequestStatus Status { get; set; }
        public string Description { get; set; }
        public ComplexTourRequest()
        {
            Tourists = new List<TouristInfo>();
            PartIds = new List<int>();
        }
        public ComplexTourRequest(int id, string title, TourRequestStatus status, List<TouristInfo> tourists, List<int> partIds, string description)
        {
            Id = id;
            Title = title;
            CreatedAt = DateTime.Now;
            Status = status;
            Tourists = tourists;
            PartIds = partIds;
            Description = description;
        }
        public string[] ToCSV()
        {
            string[] csvValues =
                {
                    Id.ToString(),
                    Title,
                    CreatedAt.ToString("dd.MM.yyyy HH:mm"),
                    Status.ToString(),
                    string.Join(";", Tourists.Select(t => t.ToCSV())),
                    string.Join(";", PartIds),
                    Description
                };
            return csvValues;
        }

        public void FromCSV(string[] values)
        {
            Id = Convert.ToInt32(values[0]);
            Title = values[1];
            CreatedAt = DateTime.ParseExact(values[2], "dd.MM.yyyy HH:mm", System.Globalization.CultureInfo.InvariantCulture);
            Status = Enum.Parse<TourRequestStatus>(values[3]);

            Tourists = string.IsNullOrWhiteSpace(values[4])
                ? new List<TouristInfo>()
                : values[4].Split(';').Select(TouristInfo.FromCSV).ToList();

            PartIds = string.IsNullOrWhiteSpace(values[5])
                ? new List<int>()
                : values[5].Split(';').Select(int.Parse).ToList();

            Description = values[6];
        }

    }
}
