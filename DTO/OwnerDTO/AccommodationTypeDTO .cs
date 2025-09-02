using BookingApp.Model.OwnerModel;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.DTO.OwnerDTO
{
    public class AccommodationTypeDTO
    {
        public int Id { get; set; }

        private string _name;
        public string Name
        {
            get => _name;
            set
            {
                _name = value;
                OnPropertyChanged(nameof(Name));
            }
        }

        
        public static AccommodationTypeDTO FromModel(AccommodationType type)
        {
            return new AccommodationTypeDTO
            {
                Id = type.Id,
                Name = type.Name
            };
        }

      
        public AccommodationType ToModel()
        {
            return new AccommodationType
            {
                Id = this.Id,
                Name = this.Name
            };
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}