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
        public class ReservationADTO : INotifyPropertyChanged
        {
            public int Id { get; set; }
            public int GuestId { get; set; }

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

            public DateTime StartDate { get; set; }
            public int NumberOfNights { get; set; }
            public int NumberOfGuests { get; set; }
            public bool CanChangeDates { get; set; }

            private DateTime _endDate;
            public DateTime EndDate
            {
                get => _endDate;
                set
                {
                    _endDate = value;
                    OnPropertyChanged(nameof(EndDate));
                }
            }

        public static ReservationADTO From(Reservation reservation, Accommodation accommodation)
        {
            return new ReservationADTO
            {
                Id = reservation.Id,
                GuestId = reservation.GuestId,
                Accommodation = accommodation,
                StartDate = reservation.StartDate,
                EndDate = reservation.EndDate,
                NumberOfGuests = reservation.NumberOfGuests,
                NumberOfNights = reservation.NumberOfNights,
                CanChangeDates = reservation.CanChangeDates
            };
        }

        public static Reservation FromDTO(ReservationADTO reservationDTO)
        {
            return new Reservation
            {
                GuestId = reservationDTO.GuestId,
                AccommodationId = reservationDTO.Accommodation.Id,
                StartDate = reservationDTO.StartDate,
                NumberOfNights = reservationDTO.NumberOfNights,
                NumberOfGuests = reservationDTO.NumberOfGuests
            };
        }

        public event PropertyChangedEventHandler PropertyChanged;
            protected void OnPropertyChanged(string propertyName)
            {
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
            }
    
    }
}
