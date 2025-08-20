using BookingApp.Model.TouristModel;
using BookingApp.Serializer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.Repository.TouristRepository
{
    public class TourReviewRepository
    {

        private const string FilePath = "../../../Resources/Data/tour_reviews.csv";

        private readonly Serializer<TourReview> _serializer;

        private List<TourReview> _tour_reviews;

        public TourReviewRepository()
        {
            _serializer = new Serializer<TourReview>();
            _tour_reviews = _serializer.FromCSV(FilePath);
        }

        public List<TourReview> GetAll()
        {
            return _serializer.FromCSV(FilePath);
        }

        public TourReview Save(TourReview tourReview)
        {
            _tour_reviews = _serializer.FromCSV(FilePath);

            var existing = _tour_reviews.FirstOrDefault(e =>
                e.Id == tourReview.Id);

            if (existing != null)
            {
                tourReview.Id = existing.Id;
                int index = _tour_reviews.IndexOf(existing);
                _tour_reviews[index] = tourReview;
            }
            else
            {
                tourReview.Id = NextId();
                _tour_reviews.Add(tourReview);
            }

            _serializer.ToCSV(FilePath, _tour_reviews);
            return tourReview;
        }

        public int NextId()
        {
            _tour_reviews = _serializer.FromCSV(FilePath);
            if (_tour_reviews.Count < 1)
            {
                return 1;
            }
            return _tour_reviews.Max(c => c.Id) + 1;
        }

        public List<TourReview> GetByExecutionId(int executionId)
        {
            _tour_reviews = _serializer.FromCSV(FilePath);
            return _tour_reviews.Where(r => r.ExecutionId == executionId).ToList();
        }
    }
}
