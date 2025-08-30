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
    internal class RequestReservationDTO : INotifyPropertyChanged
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

        private Accommodation _accommodation;
        public Accommodation Accommodation
        {
            get => _accommodation;
            set
            {
                _accommodation = value;
                OnPropertyChanged(nameof(Accommodation));
            }
        }
        public static RequestReservationDTO From(RescheduleRequest request, Accommodation accommodation, Reservation reservation)
        {
            return new RequestReservationDTO
            {
                Id = request.RequestId,
                GuestId = request.GuestId,
                Accommodation = accommodation,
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
        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
