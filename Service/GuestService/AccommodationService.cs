using BookingApp.Model;
using BookingApp.Model.OwnerModel;
using BookingApp.Repository.GuestRepository;
using BookingApp.Repository.OwnerRepository;
using BookingApp.Serializer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.Service.OwnerService
{
    class AccommodationService
    {
        ImageRepository _imageRepository = new ImageRepository();
        AccommodationRepository _accommodationRepository = new AccommodationRepository();

        public Accommodation LoadImages(Accommodation accommodation)
        {
            accommodation.Images = _imageRepository.GetByAccommodationId(accommodation.Id);
            accommodation.CurrentImageIndex = 0;
            return accommodation;
        }

        public List<Accommodation> GetAll()
        {
            return _accommodationRepository.GetAll();
        }

        public Accommodation GetById(int id)
        {
            return _accommodationRepository.GetAll().FirstOrDefault(a => a.Id == id);
        }
    }
}
