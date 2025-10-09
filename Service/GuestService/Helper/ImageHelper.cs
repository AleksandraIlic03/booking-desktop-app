using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Media.Imaging;
using BookingApp.DTO.OwnerDTO;

namespace BookingApp.Service.GuestService.Helper
{
    public static class ImageHelper
    {
        public static BitmapImage LoadBitmapImage(ImageDTO currentImage)
        {
            if (currentImage == null || string.IsNullOrWhiteSpace(currentImage.Path))
                return null;

            string path = Path.Combine(
                Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\..")),
                currentImage.Path.Replace("/", "\\")
            );

            if (!File.Exists(path)) return null;

            var bitmap = new BitmapImage();
            bitmap.BeginInit();
            bitmap.UriSource = new Uri(path, UriKind.Absolute);
            bitmap.CacheOption = BitmapCacheOption.OnLoad;
            bitmap.EndInit();
            return bitmap;
        }

        public static IEnumerable<string> GetVisibleImages(List<ImageDTO> images, int startIndex, int maxVisible = 3)
        {
            if (images == null || images.Count == 0) return Enumerable.Empty<string>();
            return images.Skip(startIndex).Take(maxVisible).Select(i => i.Path);
        }
    }
}
