using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookingApp.Model.OwnerModel;

namespace BookingApp.DTO.OwnerDTO
{
    public class ImageDTO
    {
        private int _id;
        public int Id
        {
            get => _id;
            set { _id = value; OnPropertyChanged(nameof(Id)); }
        }

        private string _path;
        public string Path
        {
            get => _path;
            set { _path = value; OnPropertyChanged(nameof(Path)); }
        }

        private int _accommodationId;
        public int AccommodationId
        {
            get => _accommodationId;
            set { _accommodationId = value; OnPropertyChanged(nameof(AccommodationId)); }
        }

       
        public static ImageDTO FromModel(Image image)
        {
            return new ImageDTO
            {
                Id = image.Id,
                Path = image.Path,
                AccommodationId = image.AccommodationId
            };
        }

       
        public Image ToModel()
        {
            return new Image
            {
                Id = this.Id,
                Path = this.Path,
                AccommodationId = this.AccommodationId
            };
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
