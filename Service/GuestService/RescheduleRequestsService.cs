using BookingApp.DTO.GuestDTO;
using BookingApp.Model.OwnerModel;
using BookingApp.Model;
using BookingApp.Repository.OwnerRepository;
using BookingApp.Service.GuestService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net;

namespace BookingApp.Service.GuestService
{
    class RescheduleRequestService
    {
        private readonly RescheduleRequestRepository _repository = new RescheduleRequestRepository();
        private readonly ReservationService _reservationService = new ReservationService();

        public RescheduleRequest CreateRequest(User guest, ReservationADTO reservationDto, DateTime newStart, DateTime newEnd)
        {
            if (reservationDto == null)
                throw new ArgumentNullException(nameof(reservationDto));

            return new RescheduleRequest
            {
                ReservationId = reservationDto.Id,
                AccommodationId = reservationDto.Accommodation.Id,
                GuestId = guest.Id,
                OldStartDate = reservationDto.StartDate,
                OldEndDate = reservationDto.StartDate.AddDays(reservationDto.NumberOfNights),
                NewStartDate = newStart,
                NewEndDate = newEnd,
                RequestDate = DateTime.Now,
                Status = RequestStatus.Pending
            };
        }

        public void SaveRequest(RescheduleRequest request)
        {
            _reservationService.UpdateCanChangeDates(request.ReservationId);
            _repository.Save(request);
        }

        public bool ValidateDates(ReservationADTO reservation, RequestReservationDTO request, out string errorMessage)
        {
            int minNights = reservation.Accommodation.MinReservationDays;
            int newNights = (request.NewEndDate - request.NewStartDate).Days;

            errorMessage = (request.NewStartDate < DateTime.Today || request.NewEndDate < DateTime.Today) ? "Dates must be in the future." :
                           (request.NewStartDate > request.NewEndDate) ? "Start date cannot be after end date." :
                           (newNights < minNights) ? $"Reservation must be at least {minNights} night{(minNights > 1 ? "s" : "")}." :
                           null;

            return errorMessage == null;
        }
    }


}
