using BookingApp.Model.OwnerModel;
using BookingApp.Repository.OwnerRepository;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Windows.Threading;

namespace BookingApp.Service.OwnerService
{
    internal class AccommodationImageService
    {
        string _destDirectory = "../../../Resources/Images/";
        private readonly ImageRepository _imageRepository = new ImageRepository();
        public Model.OwnerModel.Image SaveImage(string sourceFile)
        {
            string fileName = System.IO.Path.GetFileName(sourceFile);
            string destPath = System.IO.Path.Combine(_destDirectory, fileName);

            int counter = 1;
            while (File.Exists(destPath))
            {
                string nameWithoutExt = System.IO.Path.GetFileNameWithoutExtension(fileName);
                string ext = System.IO.Path.GetExtension(fileName);
                destPath = System.IO.Path.Combine(_destDirectory, $"{nameWithoutExt}_{counter}{ext}");
                counter++;
            }

            System.IO.File.Copy(sourceFile, destPath, overwrite: false);

            return new Model.OwnerModel.Image
            {
                Path = destPath.Replace("../../../", "") // relativna putanja
            };
        }
        private readonly DispatcherTimer _imageTimer;

        public AccommodationImageService()
        {
            _imageTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(5)
            };
        }

        public void StartImageRotation(ObservableCollection<Accommodation> accommodations)
        {
            _imageTimer.Tick += (s, e) => RotateImages(accommodations);
            _imageTimer.Start();
        }

        public void StopImageRotation()
        {
            _imageTimer.Stop();
        }

        private void RotateImages(ObservableCollection<Accommodation> accommodations)
        {
            if (accommodations == null) return;

            foreach (var accommodation in accommodations)
            {
                if (accommodation.Images != null && accommodation.Images.Count > 0)
                {
                    accommodation.CurrentImageIndex = (accommodation.CurrentImageIndex + 1) % accommodation.Images.Count;
                }
            }
        }

        public void ShowNextImage(Accommodation accommodation)
        {
            if (accommodation?.Images == null || accommodation.Images.Count == 0) return;

            accommodation.CurrentImageIndex = (accommodation.CurrentImageIndex + 1) % accommodation.Images.Count;
            RestartTimer();
        }

        public void ShowPreviousImage(Accommodation accommodation)
        {
            if (accommodation?.Images == null || accommodation.Images.Count == 0) return;

            accommodation.CurrentImageIndex = (accommodation.CurrentImageIndex - 1 + accommodation.Images.Count) % accommodation.Images.Count;
            RestartTimer();
        }

        private void RestartTimer()
        {
            _imageTimer.Stop();
            _imageTimer.Start();
        }

        public List<Model.OwnerModel.Image> SaveImages(IEnumerable<string> sourceFiles)
        {
            var images = new List<Model.OwnerModel.Image>();
            foreach (var file in sourceFiles)
            {
                var image = SaveImage(file);
                images.Add(image);
                _imageRepository.Save(image);
            }
            return images;
        }
    }
}
