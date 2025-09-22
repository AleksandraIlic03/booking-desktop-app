using BookingApp.Serializer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookingApp.Model.OwnerModel;
using BookingApp.Model.GuestModel;

namespace BookingApp.Repository.OwnerRepository
{
    internal class ImageRepository
    {

        private const string FilePath = "../../../Resources/Data/images.csv";

        private readonly Serializer<Image> _serializer;
        private List<Image> _images;

        public ImageRepository()
        {
            _serializer = new Serializer<Image>();
            _images = _serializer.FromCSV(FilePath);
        }

        public List<Image> GetByAccommodationId(int accommodationId)
        {
            _images = _serializer.FromCSV(FilePath);
            return _images.FindAll(img => img.AccommodationId == accommodationId);
        }

        public Image Save(Image image)
        {
            image.Id = NextId();
            _images = _serializer.FromCSV(FilePath);
            _images.Add(image);
            _serializer.ToCSV(FilePath, _images);
            return image;
        }
        public Image GetById(int id)
        {
            return _images.FirstOrDefault(r => r.Id == id);
        }
        private int NextId()
        {
            _images = _serializer.FromCSV(FilePath);
            if (_images.Count == 0)
                return 1;
            return _images.Max(i => i.Id) + 1;
        }

        public void DeleteByAccommodationId(int accommodationId)
        {
            _images = _serializer.FromCSV(FilePath);
            _images = _images.Where(img => img.AccommodationId != accommodationId).ToList();
            _serializer.ToCSV(FilePath, _images);
        }

        public void DeleteByPath(string path)
        {
            _images = _serializer.FromCSV(FilePath);
            _images = _images.Where(img => img.Path != path).ToList();
            _serializer.ToCSV(FilePath, _images);
        }


    }
}
