using BookingApp.Model.OwnerModel;
using BookingApp.Repository.OwnerRepository;
using BookingApp.Model;
using BookingApp.DTO.OwnerDTO;
using System;
using System.Linq;
using BookingApp.Model.GuestModel;
using BookingApp.Repository.GuestRepository;

namespace BookingApp.Service.OwnerService
{
    public class RescheduleReservationService
    {
        private readonly ReservationRepository _reservationRepo;

        public RescheduleReservationService(ReservationRepository reservationRepo)
        {
            _reservationRepo = reservationRepo;
        }

        public void ApplyReschedule(RescheduleRequestDTO requestDTO)
        {
            var request = requestDTO.ToModel();
            DeleteOverlapping(request);
            UpdateOrCreate(request);
        }

        private void DeleteOverlapping(RescheduleRequest request)
        {
            var overlapping = _reservationRepo.GetAll()
                .Where(r => r.AccommodationId == request.AccommodationId
                            && r.Id != request.ReservationId
                            && DatesOverlap(r.StartDate, r.StartDate.AddDays(r.NumberOfNights - 1),
                                            request.NewStartDate, request.NewEndDate))
                .ToList();

            foreach (var res in overlapping)
                _reservationRepo.Delete(res);
        }

        private void UpdateOrCreate(RescheduleRequest request)
        {
            var original = _reservationRepo.GetById(request.ReservationId);
            if (original != null)
            {
                original.StartDate = request.NewStartDate;
                original.NumberOfNights = (request.NewEndDate - request.NewStartDate).Days + 1;
                _reservationRepo.Update(original);
            }
            else
            {
                _reservationRepo.Add(new Reservation
                {
                    Id = _reservationRepo.NextId(),
                    GuestId = request.GuestId,
                    AccommodationId = request.AccommodationId,
                    StartDate = request.NewStartDate,
                    NumberOfNights = (request.NewEndDate - request.NewStartDate).Days + 1,
                    NumberOfGuests = 1,
                    IsReviewedByOwner = false
                });
            }
        }

        private bool DatesOverlap(DateTime start1, DateTime end1, DateTime start2, DateTime end2)
            => start1 <= end2 && start2 <= end1;

        public void Approve(RescheduleRequestDTO requestDTO)
        {
            var request = requestDTO.ToModel();
            request.Status = RequestStatus.Approved;
            if (string.IsNullOrEmpty(request.OwnerComment))
                request.OwnerComment = "Zahtev odobren.";

            requestDTO.Status = request.Status;
            requestDTO.OwnerComment = request.OwnerComment;
        }

        public void Reject(RescheduleRequestDTO requestDTO, string comment)
        {
            var request = requestDTO.ToModel();
            request.Status = RequestStatus.Rejected;
            request.OwnerComment = !string.IsNullOrEmpty(comment) ? comment : "Zahtev odbijen.";

            requestDTO.Status = request.Status;
            requestDTO.OwnerComment = request.OwnerComment;
        }
    }
}
