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
        public class AccommodationReservationDTO : INotifyPropertyChanged
        {
            public int Id { get; set; }
            public string CancelMessage { get; set; }
            public int GuestId { get; set; }
            public int OwnerId { get; set; }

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

            private string _selectedDate;
            public string SelectedDate
            {
                get => _selectedDate;
                set
                {
                    _selectedDate = value;
                    OnPropertyChanged(nameof(SelectedDate));
                }
            }
            public string Status { get; set; }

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

            private bool _canCancel;
            public bool CanCancel
            {
                get => _canCancel;
                set
                {
                    if (_canCancel != value)
                    {
                        _canCancel = value;
                        OnPropertyChanged(nameof(CanCancel));
                    }
                }
            }
        public int Count { get; set; } = 0;

        public static AccommodationReservationDTO From(Reservation reservation, Accommodation accommodation)
        {
            return new AccommodationReservationDTO
            {
                Id = reservation.Id,
                GuestId = reservation.GuestId,
                OwnerId = accommodation.OwnerId,
                Accommodation = AccommodationDTOGuest.FromModel(accommodation),
                StartDate = reservation.StartDate,
                EndDate = reservation.EndDate,
                NumberOfGuests = reservation.NumberOfGuests,
                NumberOfNights = reservation.NumberOfNights,
                CanChangeDates = reservation.CanChangeDates
            };
        }

        public static Reservation FromDTO(AccommodationReservationDTO reservationDTO)
        {
            return new Reservation
            {
                Id = reservationDTO.Id,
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
