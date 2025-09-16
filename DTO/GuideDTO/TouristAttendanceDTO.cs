using BookingApp.Model.GuideModel;
using BookingApp.DTO.TouristDTO;
using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace BookingApp.DTO.GuideDTO
{
    public class TouristAttendanceDTO : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        private TouristInfoDTO _tourist;
        private KeyPointDTO _joinedAt;

        public TouristInfoDTO Tourist
        {
            get => _tourist;
            set { _tourist = value; OnPropertyChanged(); }
        }

        public KeyPointDTO JoinedAt
        {
            get => _joinedAt;
            set { _joinedAt = value; OnPropertyChanged(); }
        }

        public TouristAttendanceDTO() { }

        public TouristAttendanceDTO(TouristAttendance model)
        {
            Tourist = new TouristInfoDTO(model.Tourist);
            JoinedAt = new KeyPointDTO(model.JoinedAt);
        }

        public TouristAttendance ToModel()
        {
            return new TouristAttendance
            {
                Tourist = Tourist.ToModel(),
                JoinedAt = JoinedAt.ToModel()
            };
        }

        private void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
