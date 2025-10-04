using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using BookingApp.DTO.GuideDTO;
using BookingApp.DTO.OwnerDTO;
using BookingApp.Model;
using BookingApp.Service;
using BookingApp.Service.GuideService;
using BookingApp.Utill;
using Microsoft.Win32;

namespace BookingApp.ViewModels
{
    public class TourFormViewModel : INotifyPropertyChanged
    {
        public TourDTO Tour { get; set; }
        public bool IsEnabled { get; set; }
        public TourDTO CreatedTour { get; private set; }
        public ObservableCollection<CultureInfo> Languages { get; set; }

        private string _newKeyPoint;
        public string NewKeyPoint
        {
            get => _newKeyPoint;
            set
            {
                _newKeyPoint = value;
                OnPropertyChanged();
            }
        }

        private DateTime? _newDate = DateTime.Today;
        public DateTime? NewDate
        {
            get => _newDate;
            set
            {
                _newDate = value;
                OnPropertyChanged();
            }
        }

        private string _newHour;
        public string NewHour
        {
            get => _newHour;
            set
            {
                _newHour = value;
                OnPropertyChanged();
            }
        }

        private string _newMinute;
        public string NewMinute
        {
            get => _newMinute;
            set
            {
                _newMinute = value;
                OnPropertyChanged();
            }
        }

        private string _newImagePath;
        public string NewImagePath
        {
            get => _newImagePath;
            set
            {
                _newImagePath = value;
                OnPropertyChanged();
            }
        }

        private KeyPointDTO _selectedKeyPoint;
        public KeyPointDTO SelectedKeyPoint
        {
            get => _selectedKeyPoint;
            set
            {
                _selectedKeyPoint = value;
                OnPropertyChanged();
            }
        }

        private DateTime _selectedStartTime;
        public DateTime SelectedStartTime
        {
            get => _selectedStartTime;
            set
            {
                _selectedStartTime = value;
                OnPropertyChanged();
            }
        }

        private string _selectedImage;
        public string SelectedImage
        {
            get => _selectedImage;
            set
            {
                _selectedImage = value;
                OnPropertyChanged();
            }
        }

        // Commands
        public RelayCommand<object> AddKeyPointCommand { get; private set; }
        public RelayCommand<object> RemoveKeyPointCommand { get; private set; }
        public RelayCommand<object> AddStartTimeCommand { get; private set; }
        public RelayCommand<object> RemoveStartTimeCommand { get; private set; }
        public RelayCommand<object> BrowseImageCommand { get; private set; }
        public RelayCommand<object> RemoveImageCommand { get; private set; }
        public RelayCommand<object> SaveCommand { get; private set; }
        public RelayCommand<object> CancelCommand { get; private set; }
        public RelayCommand<object> FocusKeyPointsCommand { get; private set; }
        public RelayCommand<object> FocusStartTimesCommand { get; private set; }
        public RelayCommand<object> FocusImagesCommand { get; private set; }

        // Events
        public event PropertyChangedEventHandler PropertyChanged;
        public event Action<bool> CloseRequested;
        public event Action<string, string> ValidationErrorOccurred;
        public event Action<string> FocusListRequested;

        private TourService _tourService;
        private TourValidationService _validationService;

        public TourFormViewModel(TourDTO existingTour = null, bool isEnabled = true)
        {
            IsEnabled = isEnabled;
            Tour = existingTour ?? CreateEmptyTour(GuideSession.LoggedInUser.Id);
            Tour.GuideId = GuideSession.LoggedInUser.Id;
            Initialize();
        }

        private void Initialize()
        {
            _tourService = new TourService();
            _validationService = new TourValidationService();

            LoadLanguages();
            InitializeCommands();
            SetupValidation();
        }

        private TourDTO CreateEmptyTour(int guideId)
        {
            return new TourDTO
            {
                GuideId = guideId,
                KeyPoints = new ObservableCollection<KeyPointDTO>(),
                StartTimes = new ObservableCollection<DateTime>(),
                ImagePaths = new ObservableCollection<string>(),
                Location = new LocationDTO(),
                Language = CultureInfo.GetCultureInfo("en"),
                Duration = new TimeSpan(1, 0, 0),
            };
        }

        private void LoadLanguages()
        {
            Languages = new ObservableCollection<CultureInfo>(
                CultureInfo
                    .GetCultures(CultureTypes.SpecificCultures)
                    .GroupBy(c => c.TwoLetterISOLanguageName)
                    .Select(g => g.First())
                    .OrderBy(c => c.EnglishName)
                    .ToList()
            );
        }

        private void SetupValidation()
        {
            _validationService.ValidationErrorOccurred += (fieldName, error) =>
                ValidationErrorOccurred?.Invoke(fieldName, error);

            Tour.PropertyChanged += (s, e) =>
            {
                _validationService.ValidateProperty(Tour, e.PropertyName);
                if (e.PropertyName == nameof(Tour.Duration))
                {
                    CheckConflictsForAllStartTimes();
                }
            };

            if (Tour.Location != null)
            {
                Tour.Location.PropertyChanged += (s, e) =>
                    _validationService.ValidateProperty(Tour, e.PropertyName);
            }
        }

        private void InitializeCommands()
        {
            AddKeyPointCommand = new RelayCommand<object>(_ => AddKeyPoint());
            RemoveKeyPointCommand = new RelayCommand<object>(_ => RemoveKeyPoint());
            AddStartTimeCommand = new RelayCommand<object>(_ => AddStartTime());
            RemoveStartTimeCommand = new RelayCommand<object>(_ => RemoveStartTime());
            RemoveImageCommand = new RelayCommand<object>(_ => RemoveImage());
            BrowseImageCommand = new RelayCommand<object>(_ => BrowseImage());
            SaveCommand = new RelayCommand<object>(_ => Save());
            CancelCommand = new RelayCommand<object>(_ => CloseRequested?.Invoke(false));
            FocusKeyPointsCommand = new RelayCommand<object>(_ =>
                FocusListRequested?.Invoke("KeyPoints")
            );
            FocusStartTimesCommand = new RelayCommand<object>(_ =>
                FocusListRequested?.Invoke("StartTimes")
            );
            FocusImagesCommand = new RelayCommand<object>(_ =>
                FocusListRequested?.Invoke("Images")
            );
        }

        private void AddKeyPoint()
        {
            if (string.IsNullOrWhiteSpace(NewKeyPoint))
                return;

            Tour.KeyPoints.Add(
                new KeyPointDTO { Order = Tour.KeyPoints.Count + 1, Name = NewKeyPoint }
            );

            NewKeyPoint = "";
            _validationService.ValidateKeyPoints(Tour.KeyPoints.Count);
        }

        private void RemoveKeyPoint()
        {
            if (SelectedKeyPoint != null)
            {
                Tour.KeyPoints.Remove(SelectedKeyPoint);
                SelectedKeyPoint = null;

                for (int i = 0; i < Tour.KeyPoints.Count; i++)
                {
                    Tour.KeyPoints[i].Order = i + 1;
                }

                _validationService.ValidateKeyPoints(Tour.KeyPoints.Count);
            }
        }

        private void AddStartTime()
        {
            if (
                !NewDate.HasValue
                || !int.TryParse(NewHour, out int h)
                || !int.TryParse(NewMinute, out int m)
            )
                return;

            if (h < 0 || h > 23 || m < 0 || m > 59)
                return;

            var dateTime = NewDate.Value.Date.AddHours(h).AddMinutes(m);
            if (dateTime < DateTime.Now)
                return;

            if (_tourService.HasConflict(dateTime, Tour.Duration, Tour.StartTimes.ToList()))
            {
                ValidationErrorOccurred?.Invoke(
                    "StartTimes",
                    "Guide already has a tour at this time!"
                );
                return;
            }

            if (dateTime < Tour.MinStartDate || dateTime > Tour.MaxStartDate)
            {
                ValidationErrorOccurred?.Invoke(
                    "StartTimes",
                    $"Start time must be between {Tour.MinStartDate:dd.MM.yyyy} and {Tour.MaxStartDate:dd.MM.yyyy}"
                );
                return;
            }

            Tour.StartTimes.Add(dateTime);
            Tour.StartTimes = new ObservableCollection<DateTime>(Tour.StartTimes.OrderBy(x => x));
            OnPropertyChanged(nameof(Tour.StartTimes));

            _validationService.ValidateStartTimes(Tour.StartTimes.Count);
        }

        private void RemoveStartTime()
        {
            if (SelectedStartTime != default)
            {
                Tour.StartTimes.Remove(SelectedStartTime);
                SelectedStartTime = default;
                _validationService.ValidateStartTimes(Tour.StartTimes.Count);
            }
        }

        private void BrowseImage()
        {
            var dlg = new OpenFileDialog
            {
                Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif|All Files|*.*",
                Multiselect = true,
            };

            if (dlg.ShowDialog() == true)
            {
                foreach (var file in dlg.FileNames)
                {
                    Tour.ImagePaths.Add(file);
                }
            }
        }

        private void RemoveImage()
        {
            if (!string.IsNullOrEmpty(SelectedImage))
            {
                Tour.ImagePaths.Remove(SelectedImage);
                SelectedImage = null;
                OnPropertyChanged(nameof(Tour.ImagePaths));
            }
        }

        private void Save()
        {
            if (!_validationService.ValidateAllFields(Tour))
                return;

            CopyImagesToProject();

            var createdTour = _tourService.CreateTour(Tour);
            CreatedTour = new TourDTO(createdTour);
            CloseRequested?.Invoke(true);
        }

        private void CopyImagesToProject()
        {
            string projectDir = System.IO.Path.GetFullPath(
                System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\..\")
            );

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

        private void CheckConflictsForAllStartTimes()
        {
            foreach (var startTime in Tour.StartTimes.ToList())
            {
                if (_tourService.HasConflict(startTime, Tour.Duration, Tour.StartTimes.Where(x => x != startTime).ToList()))
                {
                    ValidationErrorOccurred?.Invoke("Duration",
                        $"Duration change caused conflict for start time: {startTime:dd.MM.yyyy HH:mm}");
                    return;
                }
            }
        }


        protected void OnPropertyChanged(
            [System.Runtime.CompilerServices.CallerMemberName] string propertyName = null
        )
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
