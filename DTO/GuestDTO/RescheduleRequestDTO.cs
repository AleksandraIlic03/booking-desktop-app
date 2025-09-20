using BookingApp.Model.GuestModel;
using BookingApp.Model.OwnerModel;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.DTO.GuestDTO
{
    internal class RescheduleRequestDTO : INotifyPropertyChanged
    {
        public int Id { get; set; }
        public int GuestId { get; set; }
        public int NumberOfGuests { get; set; }
        public int NumberOfNights { get; set; }
        public RequestStatus Status { get; set; }
        public DateTime OldStartDate { get; set; }
        public DateTime OldEndDate { get; set; }

        public DateTime NewStartDate { get; set; }
        public DateTime NewEndDate { get; set; }

        public string OwnerComment { get; set; } = "";

        private Reservation _reservation;
        public Reservation Reservation
        {
            get => _reservation;
            set
            {
                _reservation = value;
                OnPropertyChanged(nameof(Reservation));
            }
        }

        private AccommodationDTOGuest _accommodation;
        public AccommodationDTOGuest Accommodation
        {
            get => _accommodation;
            set
            {
                _accommodation = value;
                OnPropertyChanged(nameof(Accommodation));
            }
        }
        public static RescheduleRequestDTO From(RescheduleRequest request, Accommodation accommodation, Reservation reservation)
        {
            return new RescheduleRequestDTO
            {
                Id = request.RequestId,
                GuestId = request.GuestId,
                Accommodation = AccommodationDTOGuest.FromModel(accommodation),
                NewStartDate = request.NewStartDate,
                NewEndDate = request.NewEndDate,
                OldStartDate = request.OldStartDate,
                OldEndDate = request.OldEndDate,
                Reservation = reservation,
                NumberOfGuests = reservation.NumberOfGuests,
                NumberOfNights = (request.NewEndDate - request.NewStartDate).Days,
                OwnerComment = request.OwnerComment,
                Status = request.Status
            };
        }
        public RescheduleRequest ToEntity()
        {
            return new RescheduleRequest
            {
                ReservationId = this.Reservation.Id,
                AccommodationId = this.Accommodation.Id,
                GuestId = this.GuestId,
                OldStartDate = Reservation.StartDate,
                OldEndDate = Reservation.EndDate,
                NewStartDate = this.NewStartDate,
                NewEndDate = this.NewEndDate,
                RequestDate = DateTime.Now,
                Status = RequestStatus.Pending
            };
        }
        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
