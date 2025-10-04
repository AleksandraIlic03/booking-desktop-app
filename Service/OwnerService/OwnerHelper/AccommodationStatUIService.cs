using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using BookingApp.DTO;
using BookingApp.DTO.OwnerDTO;
using BookingApp.Model;
using BookingApp.Model.OwnerModel;
using BookingApp.Repository;
using BookingApp.Repository.OwnerRepository;

namespace BookingApp.Service.OwnerService.OwnerHelper
{
    internal class AccommodationStatUIService
    {
       
        public ObservableCollection<AccommodationDTO> LoadAccommodations(int ownerId)
        {
            var accommodations = GetAccommodationsFromRepo(ownerId);
            var dtoList = accommodations.Select(a => CreateAccommodationDTO(a)).ToList();
            return new ObservableCollection<AccommodationDTO>(dtoList);
        }
        private IEnumerable<Accommodation> GetAccommodationsFromRepo(int ownerId)
        {
            var repo = new AccommodationRepository();
            return repo.GetByOwnerId(ownerId);
        }
        private AccommodationDTO CreateAccommodationDTO(Accommodation a)
        {
            var images = GetImagesForAccommodation(a.Id);

            var dto = new AccommodationDTO
            {
                Id = a.Id,
                Name = a.Name,
                Location = LocationDTO.FromModel(a.Location),
                Type = AccommodationTypeDTO.FromModel(a.Type),
                MaxGuests = a.MaxGuests,
                MinDays = a.MinReservationDays,
                CancelDeadline = a.CancellationDeadLineDays,
                Images = images
            };
            dto.InitializeImages();
            return dto;
        }
        private List<ImageDTO> GetImagesForAccommodation(int accommodationId)
        {
            var imageRepo = new ImageRepository();
            return imageRepo.GetByAccommodationId(accommodationId)
                            .Select(img => new ImageDTO { Id = img.Id, Path = img.Path })
                            .ToList();
        }
    }
}
