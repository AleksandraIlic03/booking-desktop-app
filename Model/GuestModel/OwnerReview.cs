using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;
using BookingApp.Model.OwnerModel;
using BookingApp.Serializer;


namespace BookingApp.Model
{
    public class OwnerReview : ISerializable, INotifyPropertyChanged
    {
        public int Id { get; set; }
        public int ReservationId { get; set; }
        public int Cleanliness { get; set; }
        public int OwnerBehavior { get; set; }
        public string Comment { get; set; }
        public List<Model.OwnerModel.Image> Images { get; set; } = new List<Model.OwnerModel.Image>();
        public DateTime ReviewDate { get; set; }


        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private int _currentImageIndex;

        public int CurrentImageIndex
        {
            get => _currentImageIndex;
            set
            {
                _currentImageIndex = value;
                OnPropertyChanged(nameof(CurrentImage));
                OnPropertyChanged(nameof(CurrentBitmapImage));
            }
        }

        public Image CurrentImage => Images != null && Images.Count > 0 && CurrentImageIndex < Images.Count
            ? Images[CurrentImageIndex]
            : null;


        public void FromCSV(string[] values)
        {
            Id = int.Parse(values[0]);
            ReservationId = int.Parse(values[1]);
            Cleanliness = int.Parse(values[2]);
            OwnerBehavior = int.Parse(values[3]);
            Comment = values[4];
            Images = values[5]
                .Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(idStr => new Image { Id = int.Parse(idStr) })
                .ToList();

            ReviewDate = DateTime.Parse(values[6]);
        }


        public string[] ToCSV()
        {
            return new string[]
            {
                Id.ToString(),
                ReservationId.ToString(),
                Cleanliness.ToString(),
                OwnerBehavior.ToString(),
                Comment ?? "",
                string.Join(",", Images.Select(img => img.Id)),
                ReviewDate.ToString("yyyy-MM-dd")
            };
        }

        public BitmapImage CurrentBitmapImage
        {
            get
            {
                if (CurrentImage == null || string.IsNullOrWhiteSpace(CurrentImage.Path))
                    return null;

                string relativePath = CurrentImage.Path.Replace("/", "\\");
                string baseDir = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\.."));
                string absolutePath = Path.Combine(baseDir, relativePath);

                if (!File.Exists(absolutePath))
                    return null;

                BitmapImage bitmap = new BitmapImage();
                bitmap.BeginInit();
                bitmap.UriSource = new Uri(absolutePath, UriKind.Absolute);
                bitmap.CacheOption = BitmapCacheOption.OnLoad;
                bitmap.EndInit();
                return bitmap;
            }
        }
    }
}
