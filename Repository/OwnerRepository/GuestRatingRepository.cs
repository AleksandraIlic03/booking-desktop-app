using BookingApp.Model.OwnerModel;
using BookingApp.Serializer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.Repository.OwnerRepository
{
    public class GuestRatingRepository
    {
        private const string FilePath = "../../../Resources/Data/guestRatings.csv";

        private readonly Serializer<GuestRating> _serializer;
        private List<GuestRating> _guestRatings;

        public GuestRatingRepository()
        {
            _serializer = new Serializer<GuestRating>();
            _guestRatings = _serializer.FromCSV(FilePath);
        }

        public List<GuestRating> GetAll()
        {
            _guestRatings = _serializer.FromCSV(FilePath);
            return _guestRatings;
        }

        public GuestRating GetById(int id)
        {
            _guestRatings = _serializer.FromCSV(FilePath);
            return _guestRatings.FirstOrDefault(gr => gr.Id == id);
        }

        public GuestRating Save(GuestRating guestRating)
        {
            guestRating.Id = NextId();
            _guestRatings = _serializer.FromCSV(FilePath);
            _guestRatings.Add(guestRating);
            _serializer.ToCSV(FilePath, _guestRatings);
            return guestRating;
        }

        public GuestRating Update(GuestRating guestRating)
        {
            _guestRatings = _serializer.FromCSV(FilePath);
            GuestRating existing = _guestRatings.Find(gr => gr.Id == guestRating.Id);
            if (existing != null)
            {
                int index = _guestRatings.IndexOf(existing);
                _guestRatings[index] = guestRating;
                _serializer.ToCSV(FilePath, _guestRatings);
            }
            return guestRating;
        }

        public void Delete(GuestRating guestRating)
        {
            _guestRatings = _serializer.FromCSV(FilePath);
            GuestRating found = _guestRatings.Find(gr => gr.Id == guestRating.Id);
            if (found != null)
            {
                _guestRatings.Remove(found);
                _serializer.ToCSV(FilePath, _guestRatings);
            }
        }

 
        public List<GuestRating> GetByGuestId(int guestId)
        {
            return GetAll().Where(gr => gr.GuestID == guestId).ToList();
        }

       
        public List<GuestRating> GetByRaterId(int raterId)
        {
            return GetAll().Where(gr => gr.RaterID == raterId).ToList();
        }

        private int NextId()
        {
            _guestRatings = _serializer.FromCSV(FilePath);
            if (_guestRatings.Count == 0)
                return 1;
            return _guestRatings.Max(gr => gr.Id) + 1;
        }

        public bool HasRating(int stayId)
        {
            return GetAll().Any(r => r.StayId == stayId);
        }

    }
}
