using BookingApp.DTO.OwnerDTO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.DTO.GuestDTO
{
    public class SearchParametersDTO : INotifyPropertyChanged
    {
        public string Name { get; set; }
        public string City { get; set; }
        public string Country { get; set; }
        public string Type { get; set; }

        private int _guests;
        public int Guests
        {
            get => _guests;
            set
            {
                if (_guests != value)
                {
                    _guests = value;
                    OnPropertyChanged(nameof(Guests));
                }
            }
        }

        private int _days;
        public int Days
        {
            get => _days;
            set
            {
                if (_days != value)
                {
                    _days = value;
                    OnPropertyChanged(nameof(Days));
                }
            }
        }
        public bool AdvanceSearch { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
