using BookingApp.DTO.OwnerDTO;
using BookingApp.Service.OwnerService;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.Service.GuestService
{
    public class ImageHandlerService
    {
        private readonly AccommodationImageService _imageService;
        private readonly List<string> _tempImagePaths;

        public ImageHandlerService()
        {
            _imageService = new AccommodationImageService();
            _tempImagePaths = new List<string>();
        }

        public List<ImageDTO> SelectAndSaveImages()
        {
            var dialog = new Microsoft.Win32.OpenFileDialog
            {
                Filter = "Image Files (*.png;*.jpg;*.jpeg)|*.png;*.jpg;*.jpeg",
                Multiselect = true
            };

            if (dialog.ShowDialog() != true)
                return new List<ImageDTO>();

            var imageDTOs = _imageService.SaveImages(dialog.FileNames);
            var newImages = imageDTOs.Select(dto => new ImageDTO
            {
                Id = dto.Id,
                Path = dto.Path
            }).ToList();

            foreach (var img in newImages)
            {
                _tempImagePaths.Add(img.Path);
            }

            return newImages;
        }

        public void RemoveImage(ImageDTO imageToRemove, ObservableCollection<ImageDTO> imagePaths,
            ObservableCollection<ImageDTO> selectedImages)
        {
            if (imageToRemove == null) return;

            imagePaths.Remove(imageToRemove);
            selectedImages.Remove(imageToRemove);
            _imageService.DeleteImage(imageToRemove.Path);
        }

        public void ClearTempImages()
        {
            foreach (var path in _tempImagePaths)
            {
                _imageService.DeleteImage(path);
            }
            _tempImagePaths.Clear();
        }
    }
}
