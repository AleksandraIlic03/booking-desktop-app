using System;
using System.Collections.Generic;
using System.Linq;

namespace BookingApp.Model.TouristModel
{
    public class ComplexTourRequest
    {
        int Id { get; set; }
        public List<TouristInfo> Tourists { get; set; }
        public List<int> PartIds { get; set; }
        public ComplexTourRequest()
        {
            PartIds = new List<int>();
        }
        public ComplexTourRequest(int id, List<int> partIds, List<TouristInfo> tourists)
        {
            Id = id;
            Tourists = tourists;
            PartIds = partIds;
        }
        public string[] ToCSV()
        {
            string[] csvValues =
                {
                    Id.ToString(),
                    string.Join(";", Tourists.Select(t => t.ToCSV())),
                    string.Join(";", PartIds)
                };
            return csvValues;
        }

        public void FromCSV(string[] values)
        {
            Id = Convert.ToInt32(values[0]);
            Tourists = string.IsNullOrWhiteSpace(values[1])
                ? new List<TouristInfo>()
                : values[1].Split(';').Select(TouristInfo.FromCSV).ToList();
            PartIds = string.IsNullOrWhiteSpace(values[2]) 
                ? new List<int>() 
                : values[2].Split(';').Select(int.Parse).ToList();
        }

    }
}
