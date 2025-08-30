using BookingApp.Model;
using BookingApp.Model.GuideModel;
using BookingApp.Repository.GuideRepository;
using BookingApp.Repository.OwnerRepository;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace BookingApp.ViewModel
{
    public class TourCreationData
    {
        public string Name { get; set; }
        public string City { get; set; }
        public string Country { get; set; }
        public string Description { get; set; }
        public CultureInfo Language { get; set; }
        public int Capacity { get; set; }
        public int DurationHours { get; set; }
        public int DurationMinutes { get; set; }
        public List<KeyPoint> KeyPoints { get; set; }
        public List<DateTime> StartTimes { get; set; }
        public List<string> ImagePaths { get; set; }
        public int GuideId { get; set; }
    }

    public class TourService
    {
        private readonly TourRepository _repository;
        private readonly ImageRepository _imageRepository;

        public TourService()
        {
            _repository = new TourRepository();
            _imageRepository = new ImageRepository();
        }

        public Tour CreateTour(TourCreationData data)
        {
            var duration = new TimeSpan(data.DurationHours, data.DurationMinutes, 0);
            var location = new Location { City = data.City, Country = data.Country };

            var tour = new Tour(
                data.Name,
                location,
                data.Description,
                data.Language,
                data.Capacity,
                new(data.KeyPoints),
                new(data.StartTimes),
                duration,
                new(data.ImagePaths),
                data.GuideId
            );

            return _repository.Save(tour);
        }

        public Tour GetTour(int id)
        {
            return _repository.GetById(id);
        }

        public List<Tour> GetAllTours()
        {
            return _repository.GetAll();
        }

        public List<Tour> GetToursByGuide(int guideId)
        {
            return _repository.GetAll().FindAll(t => t.GuideId == guideId);
        }
    }
}