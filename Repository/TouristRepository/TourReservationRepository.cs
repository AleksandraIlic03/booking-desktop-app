using BookingApp.Model;
using BookingApp.Model.TouristModel;
using BookingApp.Serializer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.Repository.TouristRepository
{
    public class TourReservationRepository
    {
        private const string FilePath = "../../../Resources/Data/tour_reservations.csv";

        private readonly Serializer<TourReservation> _serializer;

        private List<TourReservation> _reservations;

        public TourReservationRepository()
        {
            _serializer = new Serializer<TourReservation>();
            _reservations = _serializer.FromCSV(FilePath);
        }

        public List<TourReservation> GetAll()
        {
            return _serializer.FromCSV(FilePath);
        }

        public TourReservation Save(TourReservation reservation)
        {
            reservation.Id = NextId();
            _reservations = _serializer.FromCSV(FilePath);
            _reservations.Add(reservation);
            _serializer.ToCSV(FilePath, _reservations);
            return reservation;
        }

        public int NextId()
        {
            _reservations = _serializer.FromCSV(FilePath);
            if (_reservations.Count < 1)
            {
                return 1;
            }
            return _reservations.Max(c => c.Id) + 1;
        }

        public List<TourReservation> GetByTourId(int tourId)
        {
            return _reservations.Where(r => r.TourId == tourId).ToList();
        }

        public void Delete(TourReservation reservation)
        {
            _reservations = _serializer.FromCSV(FilePath);
            TourReservation found = _reservations.Find(a => a.Id == reservation.Id);
            if (found != null)
            {
                _reservations.Remove(found);
                _serializer.ToCSV(FilePath, _reservations);
            }
        }
    }
}
