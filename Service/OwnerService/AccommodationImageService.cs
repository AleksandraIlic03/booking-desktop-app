using BookingApp.DTO.GuestDTO;
using BookingApp.DTO.OwnerDTO;
using BookingApp.Repository.OwnerRepository;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Windows.Threading;

namespace BookingApp.Service.OwnerService
{
    internal class AccommodationImageService
    {
        private readonly string _destDirectory = "../../../Resources/Images/";
        private readonly ImageRepository _imageRepository = new ImageRepository();
        private readonly DispatcherTimer _imageTimer;

        public AccommodationImageService()
        {
            _imageTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(5)
            };
        }

        public ImageDTO SaveImage(string sourceFile, int accommodationId)
        {
            string fileName = Path.GetFileName(sourceFile);
            string destPath = Path.Combine(_destDirectory, fileName);

            int counter = 1;
            while (File.Exists(destPath))
            {
                string nameWithoutExt = Path.GetFileNameWithoutExtension(fileName);
                string ext = Path.GetExtension(fileName);
                destPath = Path.Combine(_destDirectory, $"{nameWithoutExt}_{counter}{ext}");
                counter++;
            }

            File.Copy(sourceFile, destPath, overwrite: false);

            var imageEntity = new Model.OwnerModel.Image { Path = destPath.Replace("../../../", ""), AccommodationId = accommodationId };
            var savedImage = _imageRepository.Save(imageEntity);

            var imageDto = new ImageDTO
            {
                Id = savedImage.Id,
                Path = savedImage.Path,
                AccommodationId = savedImage.AccommodationId
            };

            return imageDto;
        }

        public List<ImageDTO> SaveImages(IEnumerable<string> sourceFiles)
        {
            var images = new List<ImageDTO>();
            foreach (var file in sourceFiles)
            {
                images.Add(SaveImage(file, 0));
            }
            return images;
        }

        public void DeleteImage(string imagePath)
        {
            _imageRepository.DeleteByPath(imagePath);
        }

        public void StartImageRotation(ObservableCollection<AccommodationDTO> accommodations)
        {
            _imageTimer.Tick += (s, e) => RotateImages(accommodations);
            _imageTimer.Start();
        }

        public void StopImageRotation()
        {
            _imageTimer.Stop();
        }

        private void RotateImages(ObservableCollection<AccommodationDTO> accommodations)
        {
            if (accommodations == null) return;

            foreach (var accommodation in accommodations)
            {
                if (accommodation.Images != null && accommodation.Images.Count > 0)
                {
                    accommodation.CurrentImageIndex = (accommodation.CurrentImageIndex + 1) % accommodation.Images.Count;
                    accommodation.UpdateVisibleImages();
                }
            }
        }

        public void ShowNextImage(AccommodationDTO accommodation)
        {
            if (accommodation?.Images == null || accommodation.Images.Count == 0) return;
            accommodation.CurrentImageIndex = (accommodation.CurrentImageIndex + 1) % accommodation.Images.Count;
            accommodation.UpdateVisibleImages();
            RestartTimer();
        }

        public void ShowPreviousImage(AccommodationDTO accommodation)
        {
            if (accommodation?.Images == null || accommodation.Images.Count == 0) return;
            accommodation.CurrentImageIndex = (accommodation.CurrentImageIndex - 1 + accommodation.Images.Count) % accommodation.Images.Count;
            accommodation.UpdateVisibleImages();
            RestartTimer();
        }

        private void RestartTimer()
        {
            _imageTimer.Stop();
            _imageTimer.Start();
        }
    }
}
