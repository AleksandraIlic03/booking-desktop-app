using BookingApp.Model;
using BookingApp.Model.GuideModel;
using HarfBuzzSharp;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace BookingApp.DTO.OwnerDTO
{
    public class LocationDTO : INotifyPropertyChanged
    {
        public int Count { get; set; } = 0;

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
        public LocationDTO() { }
        public static LocationDTO FromModel(Location location)
        {
            if (location == null)
            {
                return new LocationDTO
                {
                    Id = 0,
                    City = "Nepoznata lokacija",
                    Country = ""
                };
            }

            return new LocationDTO
            {
                Id = location.Id,
                City = location.City,
                Country = location.Country
            };
        }
        public string CityAndCountry => $"{City}, {Country}";

        
        public Location ToModel()
        {
            return new Location(City, Country)
            {
                Id = this.Id
            };
        }
        public override string ToString()
        {
            return $"{City}, {Country}";
        }

        public static Location FromDTO(LocationDTO location)
        {
            return new Location
            {
                Id = location.Id,
                City = location.City,
                Country = location.Country
            };
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}