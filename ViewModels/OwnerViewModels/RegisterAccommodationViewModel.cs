using BookingApp.DTO.OwnerDTO;
using BookingApp.Model;
using BookingApp.Model.OwnerModel;
using BookingApp.Repository;
using BookingApp.Repository.OwnerRepository;
using BookingApp.Service.OwnerService;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Windows.Input;
using BookingApp.Utill.OwnerUtill;
namespace BookingApp.ViewModels.OwnerViewModels
{
    public class RegisterAccommodationViewModel
    {
        private readonly User _user;
        private readonly RegisterFormValidator _validator;
        public ObservableCollection<string> SelectedImages { get; } = new ObservableCollection<string>();
        public ICommand RemoveImageCommand { get; }
        public RegisterAccommodationViewModel(User user)
        {
            _user = user;
            _validator = new RegisterFormValidator();
            RemoveImageCommand = new RelayCommandRegisterAccommodation<string>(RemoveImage);
        }
        private void RemoveImage(string path)
        {
            if (string.IsNullOrWhiteSpace(path)) return;
            if (SelectedImages.Contains(path))
                SelectedImages.Remove(path);
        }
        public void AddImages(IEnumerable<string> files)
        {
            foreach (var f in files ?? Array.Empty<string>())
            {
                if (string.IsNullOrWhiteSpace(f)) continue;
                var abs = Path.IsPathRooted(f) ? f : Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, f));
                if (!SelectedImages.Contains(abs))
                    SelectedImages.Add(abs);
            }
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
            dto.ImagePaths = CopyImages(SelectedImages.ToArray());
            var savedAccommodation = SaveAccommodation(dto);
            SaveImages(dto.ImagePaths, savedAccommodation.Id);
            return true;
        }

        private string CopySingleImage(string file, string destFolder, string relFolder)
        {
            try
            {
                string fileName = Path.GetFileName(file);
                string destPath = Path.Combine(destFolder, fileName);

                if (!File.Exists(destPath))
                    File.Copy(file, destPath);

                return Path.Combine(relFolder, fileName).Replace("\\", "/");
            }
            catch
            {
                return null;
            }
        }
        private bool ValidateDTO(AccommodationDTO dto, out int maxGuests, out int minDays)
        {
            var formData = new RegisterFormValidator.AccommodationFormData
            {
                Name = dto.Name,
                City = dto.City,
                Country = dto.Country,
                MaxGuestsText = dto.MaxGuests.ToString(),
                MinDaysText = dto.MinDays.ToString(),
                IsApartment = dto.Type?.Name == "Apartman",
                IsHouse = dto.Type?.Name == "Kuća",
                IsCabin = dto.Type?.Name == "Koliba"
            };
            return _validator.TryValidateAccommodationForm(formData, out maxGuests, out minDays);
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
        public string[] CopyImages(string[] files)
        {
            string projectDir = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\..\"));
            string relFolder = @"Resources\Images\";
            string destFolder = Path.Combine(projectDir, relFolder);
            if (!Directory.Exists(destFolder))
                Directory.CreateDirectory(destFolder);
            return files.Select(f => CopySingleImage(f, destFolder, relFolder))
                        .Where(path => path != null)
                        .ToArray();
        }
    }
}
