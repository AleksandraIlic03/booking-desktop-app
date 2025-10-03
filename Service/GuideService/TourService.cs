using BookingApp.DTO.GuideDTO;
using BookingApp.Model;
using BookingApp.Model.GuideModel;
using BookingApp.Repository.GuideRepository;
using BookingApp.Repository.OwnerRepository;
using BookingApp.Service.GuideService;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BookingApp.Service
{
    public class TourService
    {
        private readonly TourRepository _repository;
        private readonly ImageRepository _imageRepository;
        public TourService()
        {
            _repository = new TourRepository();
            _imageRepository = new ImageRepository();
        }
        public Tour CreateTour(TourDTO tourDto)
        {
            var tour = tourDto.ToModel();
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
        public bool UpdateTour(TourDTO tourDto)
        {
            try
            {
                var tour = tourDto.ToModel();
                _repository.Update(tour);
                return true;
            }
            catch
            {
                return false;
            }
        }
        public bool DeleteTour(int tourId)
        {
            try
            {
                var tour = _repository.GetById(tourId);
                if (tour != null)
                {
                    _repository.Delete(tour);
                    return true;
                }
                return false;
            }
            catch
            {
                return false;
            }
        }
        public bool HasConflict(DateTime newStartTime, TimeSpan newDuration, List<DateTime> startTimes)
        {
            var guideId = GuideSession.LoggedInUser.Id;
            var tours = GetToursByGuide(guideId);
            tours = tours.Where(t => t.StartTimes.Any(st => st >= DateTime.Now)).ToList();

            DateTime newEnd = newStartTime.Add(newDuration);

            foreach (var start in startTimes)
            {
                DateTime end = start.Add(newDuration);

                if (newStartTime < end && start < newEnd)
                {
                    return true;
                }
            }

            foreach (var tour in tours)
            {
                foreach (var start in tour.StartTimes)
                {
                    DateTime end = start.Add(tour.Duration);

                    if (newStartTime < end && start < newEnd)
                    {
                        return true;
                    }
                }
            }
            return false;
        }
        public List<DateTime> GetAvailableSlots(DateTime startDate, DateTime endDate, TimeSpan assumedDuration)
        {
            var guideId = GuideSession.LoggedInUser.Id;
            var tours = GetToursByGuide(guideId);
            tours = tours.Where(t => t.StartTimes.Any(st => st >= DateTime.Now)).ToList();
            var availableSlots = new List<DateTime>();

            int[] hours = { 9, 12, 15, 18 };

            for (var d = startDate.Date; d <= endDate.Date; d = d.AddDays(1))
            {
                foreach (var h in hours)
                {
                    var candidateStart = d.AddHours(h);
                    var candidateEnd = candidateStart.Add(assumedDuration);

                    bool conflict = false;

                    foreach (var tour in tours)
                    {
                        foreach (var start in tour.StartTimes)
                        {
                            var end = start.Add(tour.Duration);

                            if (candidateStart < end && start < candidateEnd)
                            {
                                conflict = true;
                                break;
                            }
                        }
                        if (conflict) break;
                    }

                    if (!conflict)
                    {
                        availableSlots.Add(candidateStart);
                    }
                }
            }

            return availableSlots;
        }

    }
}