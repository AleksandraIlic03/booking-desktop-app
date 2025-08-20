using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookingApp.Model.GuideModel;
using BookingApp.Repository;
using BookingApp.Serializer;

namespace BookingApp.Model.TouristModel
{
    public class TourReview : ISerializable
    {
        public int Id { get; set; }
        public int ExecutionId { get; set; }
        public TouristInfo Tourist { get; set; }
        public KeyPoint JoinedAt { get; set; }
        public int GuideKnowledge {  get; set; }
        public int GuideLanguage {  get; set; }
        public int TourInterestingness {  get; set; }
        public string Comment { get; set; }
        public bool IsValid { get; set; }

        public string[] ToCSV()
        {
            string[] csvValues =
            {
                Id.ToString(),
                ExecutionId.ToString(),
                Tourist.ToCSV(),
                JoinedAt.ToCSV(),
                GuideKnowledge.ToString(),
                GuideLanguage.ToString(),
                TourInterestingness.ToString(),
                Comment,
                IsValid.ToString()
            };

            return csvValues;
        }

        public void FromCSV(string[] values)
        {
            Id = Convert.ToInt32(values[0]);
            ExecutionId = Convert.ToInt32(values[1]);
            Tourist = TouristInfo.FromCSV(values[2]);
            JoinedAt = KeyPoint.FromCSV(values[3]);
            GuideKnowledge = Convert.ToInt32(values[4]);
            GuideLanguage = Convert.ToInt32(values[5]);
            TourInterestingness = Convert.ToInt32(values[6]);
            Comment = values[7];
            IsValid = Convert.ToBoolean(values[8]);
        }

    }
}
