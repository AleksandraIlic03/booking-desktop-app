using BookingApp.Model.OwnerModel;
using BookingApp.Repository;
using BookingApp.Repository.OwnerRepository;
using System;
using System.IO;
using BookingApp.Model;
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

        public bool Submit(string name, string city, string country, string maxGuestsText, string minDaysText, string cancelDeadlineText,
            bool isApartment, bool isHouse, bool isCabin, string imagesText, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (!_validator.TryValidateAccommodationForm(name, city, country, maxGuestsText, minDaysText, isApartment, isHouse, isCabin,
                out int maxGuests, out int minDays))
            {
                errorMessage = "Unesi sve podatke ispravno!";
                return false;
            }

            Location location = GetOrCreateLocation(city, country);
            AccommodationType type = GetAccommodationType(isApartment, isHouse, isCabin);
            int cancelDeadline = _validator.ParseCancelDeadline(cancelDeadlineText);

            var accommodation = SaveAccommodation(name, location, type, maxGuests, minDays, cancelDeadline);
            SaveImages(imagesText, accommodation.Id);

            return true;
        }

        private AccommodationType GetAccommodationType(bool isApartment, bool isHouse, bool isCabin)
        {
            string typeName = isApartment ? "Apartman" : isHouse ? "Kuća" : "Koliba";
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

        private Accommodation SaveAccommodation(string name, Location location, AccommodationType type, int maxGuests, int minDays, int cancelDeadline)
        {
            var accommodation = new Accommodation
            {
                Name = name,
                Location = location,
                Type = type,
                MaxGuests = maxGuests,
                MinReservationDays = minDays,
                CancellationDeadLineDays = cancelDeadline,
                OwnerId = _user.Id
            };
            return new AccommodationRepository().Save(accommodation);
        }

        private void SaveImages(string imagesText, int accommodationId)
        {
            if (string.IsNullOrWhiteSpace(imagesText)) return;

            var repo = new ImageRepository();
            foreach (string path in imagesText.Split(','))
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

            string[] relativePaths = new string[files.Length];
            for (int i = 0; i < files.Length; i++)
            {
                string fileName = Path.GetFileName(files[i]);
                string destPath = Path.Combine(destFolder, fileName);
                try { if (!File.Exists(destPath)) File.Copy(files[i], destPath); } catch { /* log */ }
                relativePaths[i] = Path.Combine(relFolder, fileName).Replace("\\", "/");
            }
            return relativePaths;
        }
    }
}
