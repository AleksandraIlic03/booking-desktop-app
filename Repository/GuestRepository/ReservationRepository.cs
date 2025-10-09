using BookingApp.Model.GuestModel;
using BookingApp.Repository.OwnerRepository;
using BookingApp.Serializer;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace BookingApp.Repository.GuestRepository
{
    public class ReservationRepository : IReservationRepository
    {
        private const string FilePath = "../../../Resources/Data/reservations.csv";
        private readonly Serializer<Reservation> _serializer;
        private List<Reservation> _reservations;

        private static ReservationRepository _instance;
        private static readonly object _lock = new object();

        public ReservationRepository()
        {
            _serializer = new Serializer<Reservation>();
            _reservations = File.Exists(FilePath)
                ? _serializer.FromCSV(FilePath)
                : new List<Reservation>();
        }
        public static ReservationRepository GetInstance()
        {
            if (_instance == null)
            {
                lock (_lock)
                {
                    if (_instance == null)
                    {
                        _instance = new ReservationRepository();
                    }
                }
            }
            return _instance;
        }
        public List<Reservation> GetAll()
        {
            return _reservations;
        }

        public void Add(Reservation reservation)
        {
            reservation.Id = NextId();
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

        public List<Reservation> GetPendingReviewsByOwner(int ownerId)
        {
            var allStays = GetAll();
            var ownerAccommodationIds = GetOwnerAccommodationIds(ownerId);

            return allStays
                .Where(stay => IsPendingReview(stay, ownerAccommodationIds))
                .ToList();
        }

        private HashSet<int> GetOwnerAccommodationIds(int ownerId)
        {
            var accommodationRepo = new AccommodationRepository();
            return accommodationRepo.GetByOwnerId(ownerId)
                                    .Select(a => a.Id)
                                    .ToHashSet();
        }

        private bool IsPendingReview(Reservation stay, HashSet<int> ownerAccommodationIds)
        {
            return ownerAccommodationIds.Contains(stay.AccommodationId)
                && stay.IsReviewedByOwner == false
                && stay.EndDate < DateTime.Now;
        }


        public List<Reservation> GetGuestStaysForOwner(int ownerId)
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
        public Reservation GetById(int id)
        {
            return _reservations.FirstOrDefault(r => r.Id == id);
        }
        public void Refresh()
        {
            _reservations = File.Exists(FilePath)
                ? _serializer.FromCSV(FilePath)
                : new List<Reservation>();
        }


    }
}
