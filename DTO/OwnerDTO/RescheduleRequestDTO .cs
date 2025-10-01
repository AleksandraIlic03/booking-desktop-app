using BookingApp.Model.OwnerModel;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.DTO.OwnerDTO
{
    public class RescheduleRequestDTO
    {
        private int _requestId;
        public int RequestId
        {
            get => _requestId;
            set
            {
                if (_requestId == value) return;
                _requestId = value;
                OnPropertyChanged(nameof(RequestId));
            }

        }
        private int _reservationId;
        public int ReservationId
        {
            get => _reservationId;
            set { _reservationId = value; OnPropertyChanged(nameof(ReservationId)); }
        }
        private int _accommodationId;
        public int AccommodationId
        {
            get => _accommodationId;
            set { _accommodationId = value; OnPropertyChanged(nameof(AccommodationId)); }
        }
        private int _guestId;
        public int GuestId
        {
            get => _guestId;
            set { _guestId = value; OnPropertyChanged(nameof(GuestId)); }
        }
        private DateTime _oldStartDate;
        public DateTime OldStartDate
        {
            get => _oldStartDate;
            set { _oldStartDate = value; OnPropertyChanged(nameof(OldStartDate)); }
        }
        private DateTime _oldEndDate;
        public DateTime OldEndDate
        {
            get => _oldEndDate;
            set { _oldEndDate = value; OnPropertyChanged(nameof(OldEndDate)); }
        }
        private DateTime _newStartDate;
        public DateTime NewStartDate
        {
            get => _newStartDate;
            set { _newStartDate = value; OnPropertyChanged(nameof(NewStartDate)); }
        }
        private DateTime _newEndDate;
        public DateTime NewEndDate
        {
            get => _newEndDate;
            set { _newEndDate = value; OnPropertyChanged(nameof(NewEndDate)); }
        }
        private DateTime _requestDate;
        public DateTime RequestDate
        {
            get => _requestDate;
            set { _requestDate = value; OnPropertyChanged(nameof(RequestDate)); }
        }
        private RequestStatus _status;
        public RequestStatus Status
        {
            get => _status;
            set { _status = value; OnPropertyChanged(nameof(Status)); }
        }
        private string _ownerComment;
        public string OwnerComment
        {
            get => _ownerComment;
            set { _ownerComment = value; OnPropertyChanged(nameof(OwnerComment)); }
        }
        private bool _areNewDatesAvailable;
        public bool AreNewDatesAvailable
        {
            get => _areNewDatesAvailable;
            set { _areNewDatesAvailable = value; OnPropertyChanged(nameof(AreNewDatesAvailable)); }
        }
        public static RescheduleRequestDTO FromModel(RescheduleRequest request)
        {
            return new RescheduleRequestDTO
            {
                RequestId = request.RequestId,
                ReservationId = request.ReservationId,
                AccommodationId = request.AccommodationId,
                GuestId = request.GuestId,
                OldStartDate = request.OldStartDate,
                OldEndDate = request.OldEndDate,
                NewStartDate = request.NewStartDate,
                NewEndDate = request.NewEndDate,
                RequestDate = request.RequestDate,
                Status = request.Status,
                OwnerComment = request.OwnerComment,
                AreNewDatesAvailable = request.AreNewDatesAvailable
            };
        }
        public RescheduleRequest ToModel()
        {
            return new RescheduleRequest
            {
                RequestId = this.RequestId,
                ReservationId = this.ReservationId,
                AccommodationId = this.AccommodationId,
                GuestId = this.GuestId,
                OldStartDate = this.OldStartDate,
                OldEndDate = this.OldEndDate,
                NewStartDate = this.NewStartDate,
                NewEndDate = this.NewEndDate,
                RequestDate = this.RequestDate,
                Status = this.Status,
                OwnerComment = this.OwnerComment,
                AreNewDatesAvailable = this.AreNewDatesAvailable
            };
        }
        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}