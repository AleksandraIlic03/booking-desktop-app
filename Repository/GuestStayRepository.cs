using BookingApp.Model;
using BookingApp.Serializer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.Repository
{
    internal class GuestStayRepository
    {
        private const string FilePath = "../../../Resources/Data/guestStays.csv";

        private readonly Serializer<GuestStay> _serializer;
        private List<GuestStay> _guestStays;

        public GuestStayRepository()
        {
            _serializer = new Serializer<GuestStay>();
            _guestStays = _serializer.FromCSV(FilePath);
        }


        public List<GuestStay> GetPendingReviewsByOwner(int ownerId)
        {
            var allStays = GetAll(); // svi guest stays
            var accommodationRepo = new AccommodationRepository();
            var allAccommodations = accommodationRepo.GetAll();

            // Filtriraj boravke gde je vlasnik smeštaja ownerId, boravak nije ocenjen, i završen je
            var result = allStays.Where(stay =>
            {
                var accommodation = allAccommodations.FirstOrDefault(a => a.Id == stay.AccommodationId);
                if (accommodation == null) return false;

                return accommodation.OwnerId == ownerId
                    && stay.IsReviewedByOwner == false
                    && stay.EndDate < DateTime.Now;
            }).ToList();

            return result;
        }

      

        public List<GuestStay> GetAll()
        {
            return _serializer.FromCSV(FilePath);
        }

        public GuestStay Save(GuestStay guestStay)
        {
            guestStay.Id = NextId();
            _guestStays = _serializer.FromCSV(FilePath);
            _guestStays.Add(guestStay);
            _serializer.ToCSV(FilePath, _guestStays);
            return guestStay;
        }

        public GuestStay Update(GuestStay guestStay)
        {
            _guestStays = _serializer.FromCSV(FilePath);
            GuestStay current = _guestStays.Find(gs => gs.Id == guestStay.Id);
            int index = _guestStays.IndexOf(current);
            if (index >= 0)
            {
                _guestStays.RemoveAt(index);
                _guestStays.Insert(index, guestStay);
                _serializer.ToCSV(FilePath, _guestStays);
            }
            return guestStay;
        }

        public void Delete(GuestStay guestStay)
        {
            _guestStays = _serializer.FromCSV(FilePath);
            GuestStay found = _guestStays.Find(gs => gs.Id == guestStay.Id);
            if (found != null)
            {
                _guestStays.Remove(found);
                _serializer.ToCSV(FilePath, _guestStays);
            }
        }

        public GuestStay GetById(int id)
        {
            _guestStays = _serializer.FromCSV(FilePath);
            return _guestStays.FirstOrDefault(gs => gs.Id == id);
        }

        public List<GuestStay> GetByGuestId(int guestId)
        {
            return GetAll().Where(gs => gs.GuestId == guestId).ToList();
        }

        public List<GuestStay> GetByAccommodationId(int accommodationId)
        {
            return GetAll().Where(gs => gs.AccommodationId == accommodationId).ToList();
        }

        private int NextId()
        {
            _guestStays = _serializer.FromCSV(FilePath);
            if (_guestStays.Count == 0)
                return 1;
            return _guestStays.Max(gs => gs.Id) + 1;
        }

        public List<GuestStay> GetGuestStaysForOwner(int ownerId)
        {
            var accommodationRepo = new AccommodationRepository();
            var allStays = GetAll(); 

            var ownerAccommodationIds = accommodationRepo
                .GetByOwnerId(ownerId)
                .Select(a => a.Id)
                .ToHashSet();

            return allStays
                .Where(stay => ownerAccommodationIds.Contains(stay.AccommodationId))
                .ToList();
        }


    }
}
