using BookingApp.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.DTO.OwnerDTO
{
    public class LocationDTO
    {
        private int _id;
        public int Id
        {
            get => _id;
            set { _id = value; OnPropertyChanged(nameof(Id)); }
        }

        private string _city;
        public string City
        {
            get => _city;
            set { _city = value; OnPropertyChanged(nameof(City)); }
        }

        private string _country;
        public string Country
        {
            get => _country;
            set { _country = value; OnPropertyChanged(nameof(Country)); }
        }

        // Konverzija iz modela u DTO
        public static LocationDTO FromModel(Location location)
        {
            return new LocationDTO
            {
                Id = location.Id,
                City = location.City,
                Country = location.Country
            };
        }

        // Konverzija iz DTO u model
        public Location ToModel()
        {
            return new Location
            {
                Id = this.Id,
                City = this.City,
                Country = this.Country
            };
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}