using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookingApp.Model;
using BookingApp.Serializer;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using BookingApp.Model.OwnerModel;
using BookingApp.Repository.GuestRepository;
using BookingApp.Model.GuestModel;


namespace BookingApp.Repository.OwnerRepository
{
    internal class RescheduleRequestRepository
    {

        private const string FilePath = "../../../Resources/Data/reschedule_requests.csv";

        private readonly Serializer<RescheduleRequest> _serializer;
        private List<RescheduleRequest> _requests;

        public RescheduleRequestRepository()
        {
            _serializer = new Serializer<RescheduleRequest>();
            _requests = _serializer.FromCSV(FilePath);
        }

        public List<RescheduleRequest> GetAll()
        {
            _requests = _serializer.FromCSV(FilePath);
            return _requests;
        }

        public RescheduleRequest Save(RescheduleRequest request)
        {
            request.RequestId = NextId();
            _requests = _serializer.FromCSV(FilePath);
            _requests.Add(request);
            _serializer.ToCSV(FilePath, _requests);
            return request;
        }

        public RescheduleRequest Update(RescheduleRequest request)
        {
            _requests = _serializer.FromCSV(FilePath);
            var current = _requests.Find(r => r.RequestId == request.RequestId);
            if (current != null)
            {
                int index = _requests.IndexOf(current);
                _requests.Remove(current);
                _requests.Insert(index, request);
                _serializer.ToCSV(FilePath, _requests);
            }
            return request;
        }

        public void Delete(RescheduleRequest request)
        {
            _requests = _serializer.FromCSV(FilePath);
            var found = _requests.Find(r => r.RequestId == request.RequestId);
            if (found != null)
            {
                _requests.Remove(found);
                _serializer.ToCSV(FilePath, _requests);
            }
        }

        public RescheduleRequest GetById(int requestId)
        {
            _requests = _serializer.FromCSV(FilePath);
            return _requests.FirstOrDefault(r => r.RequestId == requestId);
        }

        public List<RescheduleRequest> GetByOwnerId(int ownerId)
        {
            // Ako je potrebno filtrirati po ownerId,
            // Pretpostavljam da treba da se pretraga radi preko AccommodationId i da postoji neki način da se dođe do ownera.
            // Ovo je primer ako imaš pristup AccommodationRepository da dobiješ ownerId po AccommodationId.

            var accommodationRepo = new AccommodationRepository();
            _requests = _serializer.FromCSV(FilePath);

            return _requests.Where(r =>
            {
                var accommodation = accommodationRepo.GetById(r.AccommodationId);
                return accommodation != null && accommodation.OwnerId == ownerId;
            }).ToList();
        }

        private int NextId()
        {
            _requests = _serializer.FromCSV(FilePath);
            if (_requests.Count == 0)
                return 1;
            return _requests.Max(r => r.RequestId) + 1;
        }


        public bool AreDatesAvailable(int accommodationId, DateTime newStartDate, DateTime newEndDate, int? excludeReservationId = null)
        {
            var reservationRepo = new ReservationRepository();
            var reservations = reservationRepo.GetAll();

            foreach (var reservation in reservations)
            {
                if (reservation.AccommodationId == accommodationId)
                {
                    if (excludeReservationId.HasValue && reservation.Id == excludeReservationId.Value)
                        continue;

                    if (newStartDate <= reservation.EndDate && newEndDate >= reservation.StartDate)
                    {
                        return false; // Datumi su zauzeti
                    }
                }
            }
            return true; // Datumi slobodni
        }



        public List<RescheduleRequest> GetRequestsFromLastMonth()
        {
            DateTime cutoffDate = DateTime.Now.AddMonths(-1);
            return GetAll().Where(r => r.RequestDate >= cutoffDate).ToList();
        }

        public List<RescheduleRequest> GetRequestByGuestId(int guestId)
        {
            return _requests.Where(r => r.GuestId == guestId)
                            .ToList();
        }

        public void ApproveRequest(RescheduleRequest request)
        {
            var reservationRepo = new ReservationRepository();
            var reservation = reservationRepo.GetById(request.ReservationId);

            if (reservation != null)
            {
                reservation.StartDate = request.NewStartDate;
                reservation.EndDate = request.NewEndDate;
                reservationRepo.Update(reservation);
            }

            request.Status = RequestStatus.Approved;
            request.OwnerComment = "";
            Update(request);
        }



    }
}
