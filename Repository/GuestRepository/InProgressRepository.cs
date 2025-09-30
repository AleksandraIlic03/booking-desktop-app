using BookingApp.DTO.GuestDTO;
using BookingApp.Model;
using BookingApp.Model.GuestModel;
using BookingApp.Model.OwnerModel;
using BookingApp.Repository.OwnerRepository;
using BookingApp.Serializer;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace BookingApp.Repository.GuestRepository
{
    public class InProgressRepository
    {
        private const string FilePath = "../../../Resources/Data/in_progress.csv";
        private readonly Serializer<Reservation> _serializer;
        private List<Reservation> _reservations;
        private readonly AccommodationRepository _accommodationRepository = new AccommodationRepository();

        public InProgressRepository()
        {
            _serializer = new Serializer<Reservation>();
            _reservations = File.Exists(FilePath)
                ? _serializer.FromCSV(FilePath)
                : new List<Reservation>();
        }

        public void Add(Reservation reservation)
        {
            _reservations.Add(reservation);
            Save();
        }

        public void Delete(int guestId)
        {
            var last = _reservations.LastOrDefault(r => r.GuestId == guestId);
            if (last == null) return;

            _reservations.Remove(last);
            Save();
        }

        private void Save()
        {
            _serializer.ToCSV(FilePath, _reservations);
        }

        public AccommodationReservationDTO LoadLast(int guestId)
        {
            var last = _reservations.LastOrDefault(r => r.GuestId == guestId);
            if (last == null) return null;

            var acc = _accommodationRepository.GetById(last.AccommodationId);
            return new AccommodationReservationDTO
            {
                Id = last.Id,
                GuestId = last.GuestId,
                Accommodation = AccommodationDTOGuest.FromModel(acc),
                StartDate = last.StartDate,
                EndDate = last.EndDate,
                NumberOfNights = last.NumberOfNights,
                NumberOfGuests = last.NumberOfGuests
            };
        }
    }
}
