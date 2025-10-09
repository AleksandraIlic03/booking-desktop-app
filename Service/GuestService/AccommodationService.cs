using BookingApp.Model;
using BookingApp.Model.OwnerModel;
using BookingApp.Repository.GuestRepository;
using BookingApp.Repository.OwnerRepository;
using BookingApp.Serializer;
using BookingApp.Service.GuestService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.Service.OwnerService
{
    public class AccommodationService
    {
        ImageRepository _imageRepository = new ImageRepository();
        AccommodationRepository _accommodationRepository = new AccommodationRepository();
        OwnerReviewService _ownerReviewService;
        private OwnerReviewService OwnerReviewService
        {
            get
            {
                if (_ownerReviewService == null)
                    _ownerReviewService = new OwnerReviewService();
                return _ownerReviewService;
            }
        }
        public Accommodation LoadImages(Accommodation accommodation)
        {
            if (accommodation == null) return null;
            accommodation.Images = _imageRepository.GetByAccommodationId(accommodation.Id);
            accommodation.CurrentImageIndex = 0;
            return accommodation;
        }
        public Accommodation GetAccommodationWithImages(int accommodationId)
        {
            var acc = GetById(accommodationId);
            return LoadImages(acc);
        }
        public List<Accommodation> GetAll()
        {
            return _accommodationRepository.GetAll();
        }

        public Accommodation GetById(int id)
        {
            return _accommodationRepository.GetAll().FirstOrDefault(a => a.Id == id);
        }

        public void Update(Accommodation accommodation)
        {
            _accommodationRepository.Update(accommodation);
        }

        public void UpdateAccommodationRating(int accommodationId)
        {
            var reviews = OwnerReviewService.GetReviewsByAccommodationId(accommodationId);


            if (reviews == null || !reviews.Any())
                return;

            double avg = reviews.Average(r => (r.Cleanliness + r.OwnerBehavior) / 2.0);

            var accommodation = _accommodationRepository.GetById(accommodationId);

            if (accommodation == null)
                return;

            accommodation.Rating = avg;

            _accommodationRepository.Update(accommodation);
        }

        public List<Accommodation> GetAllRating()
        {
            var all = _accommodationRepository.GetAll();

            foreach (var a in all)
            {
                UpdateAccommodationRating(a.Id);
            }

            return _accommodationRepository.GetAll(); 
        }
        public List<Accommodation> GetAllWithUpdatedRatings()
        {
            var all = _accommodationRepository.GetAll();
            foreach (var a in all)
            {
                UpdateAccommodationRating(a.Id);
            }
            return _accommodationRepository.GetAll();
        }
        public List<Accommodation> GetByOwnerId(int ownerId)
        {
            return _accommodationRepository.GetByOwnerId(ownerId);
        }
        public void ToggleFavorite(int accommodationId)
        {
            var acc = GetById(accommodationId);
            acc.IsFavorite = !acc.IsFavorite;
            Update(acc);
        }


    }
}
