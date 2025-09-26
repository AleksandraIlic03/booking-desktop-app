using BookingApp.Serializer;
using System;
using System.Collections.Generic;

namespace BookingApp.Model.TouristModel
{
    public enum ComplexTourStatus
    {
        Pending,
        Accepted,
        Invalid
    }

    public class ComplexTourRequest : ISerializable
    {
        public int Id { get; set; }

        public List<SpecialTourRequest> Parts { get; set; } = new List<SpecialTourRequest>();

        public ComplexTourStatus Status { get; set; }

        public DateTime CreatedAt { get; set; }

        public int TouristId { get; set; }

        public string[] ToCSV()
        {
            return new string[]
            {
                Id.ToString(),
                TouristId.ToString(),
                Status.ToString(),
                CreatedAt.ToString("o"),
                string.Join(";", Parts.ConvertAll(p => p.Id.ToString()))
            };
        }

        public void FromCSV(string[] values)
        {
            Id = int.Parse(values[0]);
            TouristId = int.Parse(values[1]);
            Status = Enum.Parse<ComplexTourStatus>(values[2]);
            CreatedAt = DateTime.Parse(values[3]);
        }
    }
}
