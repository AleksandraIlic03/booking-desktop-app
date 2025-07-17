using BookingApp.Model;
using BookingApp.Serializer;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace BookingApp.Repository
{
    public class ReservationRepository
    {
        private const string FilePath = "../../../Resources/Data/reservations.csv";
        private readonly Serializer<Reservation> _serializer;
        private List<Reservation> _reservations;

        public ReservationRepository()
        {
            _serializer = new Serializer<Reservation>();
            _reservations = File.Exists(FilePath)
                ? _serializer.FromCSV(FilePath)
                : new List<Reservation>();
        }

        public List<Reservation> GetAll()
        {
            return _reservations;
        }

        public void Add(Reservation reservation)
        {
            _reservations.Add(reservation);
            Save();
        }

        public void Save()
        {
            _serializer.ToCSV(FilePath, _reservations);
        }

        public int NextId()
        {
            return _reservations.Count == 0 ? 1 : _reservations.Max(r => r.Id) + 1;
        }

        public void Delete(Reservation reservation)
        {
            _reservations.Remove(reservation);
            Save();
        }

        public void Update(Reservation reservation)
        {
            var existing = _reservations.FirstOrDefault(r => r.Id == reservation.Id);
            if (existing != null)
            {
                _reservations.Remove(existing);
                _reservations.Add(reservation);
                Save();
            }
        }
    }
}
