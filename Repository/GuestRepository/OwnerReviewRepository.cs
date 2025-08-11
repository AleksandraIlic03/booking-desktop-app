using BookingApp.Model;
using BookingApp.Model.GuestModel;
using BookingApp.Serializer;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Controls;

namespace BookingApp.Repository.GuestRepository
{
    public class OwnerReviewRepository : IOwnerReviewRepository
    {
        private const string FilePath = "../../../Resources/Data/owner_reviews.csv";
        private readonly Serializer<OwnerReview> _serializer;
        private List<OwnerReview> _reviews;

        public OwnerReviewRepository()
        {
            _serializer = new Serializer<OwnerReview>();
            _reviews = File.Exists(FilePath)
                ? _serializer.FromCSV(FilePath)
                : new List<OwnerReview>();
        }

        public OwnerReview Save(OwnerReview review)
        {
            review.Id = NextId();
            _reviews.Add(review);

            string directory = Path.GetDirectoryName(FilePath);
            if (!Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            _serializer.ToCSV(FilePath, _reviews);
            return review;
        }

        public bool ExistsForReservation(int reservationId)
        {
            return _reviews.Any(r => r.ReservationId == reservationId);
        }

        public OwnerReview GetByReservationId(int reservationId)
        {
            return _reviews.FirstOrDefault(r => r.ReservationId == reservationId);
        }

        public List<OwnerReview> GetAll()
        {
            return _reviews;
        }

        private int NextId()
        {
            return _reviews.Any() ? _reviews.Max(r => r.Id) + 1 : 1;
        }
    }
}
