using BookingApp.DTO.TouristDTO;
using BookingApp.Model;
using BookingApp.Model.TouristModel;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;

namespace BookingApp.DTO
{
    public class TourReservationDTO : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        private int _id;
        private int _tourId;
        private ObservableCollection<TouristInfoDTO> _tourists;
        private DateTime _reservationDate;
        private int _touristCount;

        public int Id
        {
            get => _id;
            set { _id = value; OnPropertyChanged(); }
        }

        public int TourId
        {
            get => _tourId;
            set { _tourId = value; OnPropertyChanged(); }
        }

        public ObservableCollection<TouristInfoDTO> Tourists
        {
            get => _tourists;
            set { _tourists = value; OnPropertyChanged(); }
        }

        public DateTime ReservationDate
        {
            get => _reservationDate;
            set { _reservationDate = value; OnPropertyChanged(); }
        }

        public int TouristCount
        {
            get => _touristCount;
            set { _touristCount = value; OnPropertyChanged(); }
        }

        public TourReservationDTO() { }

        public TourReservationDTO(TourReservation reservation)
        {
            Id = reservation.Id;
            TourId = reservation.TourId;
            Tourists = new ObservableCollection<TouristInfoDTO>(
                reservation.Tourists.Select(t => new TouristInfoDTO(t))
            );
            ReservationDate = reservation.ReservationDate;
            TouristCount = reservation.TouristCount;
        }

        public TourReservation ToModel()
        {
            return new TourReservation(
                TourId,
                new List<TouristInfo>(Tourists.Select(t => t.ToModel())),
                ReservationDate,
                TouristCount
            )
            {
                Id = this.Id
            };
        }

        private void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
