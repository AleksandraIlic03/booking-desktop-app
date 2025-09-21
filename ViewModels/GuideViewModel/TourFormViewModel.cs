using BookingApp.DTO.GuideDTO;
using BookingApp.Model;
using BookingApp.Utill;
using BookingApp.Service;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using Microsoft.Win32;

namespace BookingApp.ViewModels
{
    public class TourFormViewModel : INotifyPropertyChanged
    {
        public TourDTO Tour { get; set; }
        public bool IsReadOnly { get; set; }
        public TourDTO CreatedTour { get; private set; }
        public ObservableCollection<CultureInfo> Languages { get; set; }

        private string _newKeyPoint;
        public string NewKeyPoint
        {
            get => _newKeyPoint;
            set { _newKeyPoint = value; OnPropertyChanged(); }
        }

        private DateTime? _newDate = DateTime.Today;
        public DateTime? NewDate
        {
            get => _newDate;
            set { _newDate = value; OnPropertyChanged(); }
        }

        private string _newHour;
        public string NewHour
        {
            get => _newHour;
            set { _newHour = value; OnPropertyChanged(); }
        }

        private string _newMinute;
        public string NewMinute
        {
            get => _newMinute;
            set { _newMinute = value; OnPropertyChanged(); }
        }

        private string _newImagePath;
        public string NewImagePath
        {
            get => _newImagePath;
            set { _newImagePath = value; OnPropertyChanged(); }
        }

        // Commands
        public RelayCommand<object> AddKeyPointCommand { get; private set; }
        public RelayCommand<object> AddStartTimeCommand { get; private set; }
        public RelayCommand<object> AddImagePathCommand { get; private set; }
        public RelayCommand<object> BrowseImageCommand { get; private set; }
        public RelayCommand<object> SaveCommand { get; private set; }
        public RelayCommand<object> CancelCommand { get; private set; }

        // Events
        public event PropertyChangedEventHandler PropertyChanged;
        public event Action<bool> CloseRequested;
        public event Action<string, string> ValidationErrorOccurred;

        private TourService _tourService;
        private TourValidationService _validationService;

        public TourFormViewModel(int guideId)
        {
            IsReadOnly = false;
            Tour = CreateEmptyTour(guideId);
            Initialize();
        }

        public TourFormViewModel(TourDTO selectedTour)
        {
            IsReadOnly = true;
            Tour = selectedTour;
            Initialize();
        }

        private void Initialize()
        {
            _tourService = new TourService();
            _validationService = new TourValidationService();

            LoadLanguages();
            InitializeCommands();

            if (!IsReadOnly)
            {
                SetupValidation();
            }
        }

        private TourDTO CreateEmptyTour(int guideId)
        {
            return new TourDTO
            {
                GuideId = guideId,
                KeyPoints = new ObservableCollection<KeyPointDTO>(),
                StartTimes = new ObservableCollection<DateTime>(),
                ImagePaths = new ObservableCollection<string>(),
                Location = new Location(),
                Language = CultureInfo.GetCultureInfo("en-US")
            };
        }

        private void LoadLanguages()
        {
            Languages = new ObservableCollection<CultureInfo>(
                CultureInfo.GetCultures(CultureTypes.SpecificCultures));
        }

        private void SetupValidation()
        {
            _validationService.ValidationErrorOccurred += (fieldName, error) =>
                ValidationErrorOccurred?.Invoke(fieldName, error);

            Tour.PropertyChanged += (s, e) =>
                _validationService.ValidateProperty(Tour, e.PropertyName);
        }

        private void InitializeCommands()
        {
            AddKeyPointCommand = new RelayCommand<object>(_ => AddKeyPoint());
            AddStartTimeCommand = new RelayCommand<object>(_ => AddStartTime());
            AddImagePathCommand = new RelayCommand<object>(_ => AddImagePath());
            BrowseImageCommand = new RelayCommand<object>(_ => BrowseImage());
            SaveCommand = new RelayCommand<object>(_ => Save());
            CancelCommand = new RelayCommand<object>(_ => CloseRequested?.Invoke(false));
        }

        private void AddKeyPoint()
        {
            if (string.IsNullOrWhiteSpace(NewKeyPoint)) return;

            Tour.KeyPoints.Add(new KeyPointDTO
            {
                Order = Tour.KeyPoints.Count + 1,
                Name = NewKeyPoint
            });

            NewKeyPoint = "";
            _validationService.ValidateKeyPoints(Tour.KeyPoints.Count);
        }

        private void AddStartTime()
        {
            if (!NewDate.HasValue ||
                !int.TryParse(NewHour, out int h) ||
                !int.TryParse(NewMinute, out int m)) return;

            var dateTime = NewDate.Value.Date.AddHours(h).AddMinutes(m);
            Tour.StartTimes.Add(dateTime);
            Tour.StartTimes = new ObservableCollection<DateTime>(Tour.StartTimes.OrderBy(x => x));
            OnPropertyChanged(nameof(Tour.StartTimes));

            _validationService.ValidateStartTimes(Tour.StartTimes.Count);
        }

        private void AddImagePath()
        {
            if (string.IsNullOrWhiteSpace(NewImagePath)) return;

            Tour.ImagePaths.Add(NewImagePath);
            NewImagePath = "";
        }

        private void BrowseImage()
        {
            var dlg = new OpenFileDialog
            {
                Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif|All Files|*.*"
            };

            if (dlg.ShowDialog() == true)
            {
                Tour.ImagePaths.Add(dlg.FileName);
            }
        }

        private void Save()
        {
            if (!_validationService.ValidateAllFields(Tour)) return;

            CopyImagesToProject();

            var createdTour = _tourService.CreateTour(Tour);
            CreatedTour = new TourDTO(createdTour);
            CloseRequested?.Invoke(true);
        }

        private void CopyImagesToProject()
        {
            string projectDir = System.IO.Path.GetFullPath(
                System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\..\"));

            string imagesDir = System.IO.Path.Combine(projectDir, "Resources", "Images", "Tours");
            if (!System.IO.Directory.Exists(imagesDir))
                System.IO.Directory.CreateDirectory(imagesDir);

            var newPaths = new ObservableCollection<string>();

            foreach (var srcPath in Tour.ImagePaths)
            {
                string fileName = System.IO.Path.GetFileName(srcPath);
                string destPath = System.IO.Path.Combine(imagesDir, fileName);

                int counter = 1;
                while (System.IO.File.Exists(destPath))
                {
                    string nameWithoutExt = System.IO.Path.GetFileNameWithoutExtension(fileName);
                    string ext = System.IO.Path.GetExtension(fileName);
                    fileName = $"{nameWithoutExt}_{counter}{ext}";
                    destPath = System.IO.Path.Combine(imagesDir, fileName);
                    counter++;
                }

                System.IO.File.Copy(srcPath, destPath, true);

                newPaths.Add(System.IO.Path.Combine("Resources", "Images", "Tours", fileName));
            }

            Tour.ImagePaths = newPaths;
            OnPropertyChanged(nameof(Tour.ImagePaths));
        }


        protected void OnPropertyChanged([System.Runtime.CompilerServices.CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}