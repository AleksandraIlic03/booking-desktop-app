using BookingApp.Model;
using BookingApp.Model.OwnerModel;
using BookingApp.Repository;
using BookingApp.Repository.OwnerRepository;
using System;
using System.IO;
using System.Linq;
using BookingApp.DTO.OwnerDTO;
using BookingApp.Service.OwnerService;

namespace BookingApp.ViewModels.OwnerViewModels
{
    internal class RegisterAccommodationViewModel
    {
        private readonly User _user;
        private readonly RegisterFormValidator _validator;
        public RegisterAccommodationViewModel(User user)
        {
            _user = user;
            _validator = new RegisterFormValidator();
        }
        public bool Submit(AccommodationDTO dto, out string errorMessage)
        {
            errorMessage = string.Empty;
            if (!ValidateDTO(dto, out int maxGuests, out int minDays))
            {
                errorMessage = "Unesi sve podatke ispravno!";
                return false;
            }
            dto.MaxGuests = maxGuests;
            dto.MinDays = minDays;
            dto.CancelDeadline = Math.Max(dto.CancelDeadline, 1);
            var savedAccommodation = SaveAccommodation(dto);
            SaveImages(dto.ImagePaths, savedAccommodation.Id);
            return true;
        }
        private bool ValidateDTO(AccommodationDTO dto, out int maxGuests, out int minDays)
        {
            return _validator.TryValidateAccommodationForm(
                dto.Name,
                dto.City,
                dto.Country,
                dto.MaxGuests.ToString(),
                dto.MinDays.ToString(),
                dto.Type?.Name == "Apartman",
                dto.Type?.Name == "Kuća",
                dto.Type?.Name == "Koliba",
                out maxGuests,
                out minDays
            );
        }
        private Accommodation SaveAccommodation(AccommodationDTO dto)
        {
            var accommodation = new Accommodation
            {
                Name = dto.Name,
                Location = GetOrCreateLocation(dto.City, dto.Country),
                Type = GetAccommodationType(dto.Type?.Name),
                MaxGuests = dto.MaxGuests,
                MinReservationDays = dto.MinDays,
                CancellationDeadLineDays = dto.CancelDeadline,
                OwnerId = _user.Id
            };

            return new AccommodationRepository().Save(accommodation);
        }
        private AccommodationType GetAccommodationType(string typeName)
        {
            if (string.IsNullOrEmpty(typeName))
                typeName = "Apartman";
            return new AccommodationTypeRepository().GetOrCreateByName(typeName);
        }
        private Location GetOrCreateLocation(string city, string country)
        {
            var repo = new LocationRepository();
            var loc = repo.GetByCityAndCountry(city, country);
            if (loc == null)
                loc = repo.Save(new Location { City = city, Country = country });
            return loc;
        }
        private void SaveImages(string[] imagePaths, int accommodationId)
        {
            if (imagePaths == null || imagePaths.Length == 0) return;
            var repo = new ImageRepository();
            foreach (string path in imagePaths)
            {
                string trimmed = path.Trim();
                if (!string.IsNullOrEmpty(trimmed))
                    repo.Save(new Image(trimmed, accommodationId));
            }
        }
        public string[] CopyImagesToProject(string[] files)
        {
            string projectDir = AppDomain.CurrentDomain.BaseDirectory;
            string relFolder = @"Resources\Images\";
            string destFolder = Path.Combine(projectDir, relFolder);
            if (!Directory.Exists(destFolder)) Directory.CreateDirectory(destFolder);

            return files.Select(f =>
            {
                string fileName = Path.GetFileName(f);
                string destPath = Path.Combine(destFolder, fileName);
                try { if (!File.Exists(destPath)) File.Copy(f, destPath); } catch { /* log */ }
                return Path.Combine(relFolder, fileName).Replace("\\", "/");
            }).ToArray();
        }
    }
}
