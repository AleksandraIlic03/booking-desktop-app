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
        public void SaveRequest(RescheduleRequestDTO dto)
        {
            var request = dto.ToEntity();
            _reservationService.UpdateCanChangeDates(request.ReservationId);
            _repository.Save(request);
        }

        public bool ValidateDates(Accommodation accommodation, RescheduleRequestDTO request, out string errorMessage)
        {
            int minNights = accommodation.MinReservationDays;
            int newNights = (request.NewEndDate - request.NewStartDate).Days;

            if (AreDatesInPast(request))
            {
                errorMessage = "Dates must be in the future.";
                return false;
            }

            if (IsStartAfterEnd(request))
            {
                errorMessage = "Start date cannot be after end date.";
                return false;
            }

            if (IsTooShort(newNights, minNights))
            {
                errorMessage = $"Reservation must be at least {minNights} night.";
                return false;
            }

            errorMessage = null;
            return true;
        }
        private bool AreDatesInPast(RescheduleRequestDTO request) => request.NewStartDate < DateTime.Today || request.NewEndDate < DateTime.Today;
        private bool IsStartAfterEnd(RescheduleRequestDTO request) => request.NewStartDate > request.NewEndDate;
        private bool IsTooShort(int newNights, int minNights) => newNights < minNights;
    }


}
