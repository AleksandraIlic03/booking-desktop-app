using BookingApp.Model.GuideModel;
using BookingApp.Utill;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Linq;

namespace BookingApp.ViewModel
{
    public class TourFormViewModel : INotifyPropertyChanged
    {
        public TourService _tourService;
        public ValidationService _validationService;

        public TourBasicInfo BasicInfo { get; }
        public TourDuration Duration { get; }
        public KeyPointsManager KeyPointsManager { get; }
        public StartTimesManager StartTimesManager { get; }
        public ImagePathsManager ImagePathsManager { get; }

        public Tour SelectedTour { get; set; }
        public Tour CreatedTour { get; private set; }
        public int GuideId { get; set; }
        public bool IsReadOnly { get; set; }

        public ObservableCollection<CultureInfo> Languages { get; set; }

        public RelayCommand<object> AddKeyPointCommand { get; private set; }
        public RelayCommand<object> AddStartTimeCommand { get; private set; }
        public RelayCommand<object> AddImagePathCommand { get; private set; }
        public RelayCommand<object> SaveCommand { get; private set; }
        public RelayCommand<object> CancelCommand { get; private set; }
        public RelayCommand<object> BrowseImageCommand { get; private set; }

        public event PropertyChangedEventHandler PropertyChanged;
        public event Action<bool> CloseRequested;
        public event Action<string, string> ValidationErrorOccurred;

        public TourFormViewModel(int guideId)
        {
            GuideId = guideId;
            IsReadOnly = false;

            BasicInfo = new TourBasicInfo();
            Duration = new TourDuration();
            KeyPointsManager = new KeyPointsManager();
            StartTimesManager = new StartTimesManager();
            ImagePathsManager = new ImagePathsManager();

            InitializeCommands();
            InitializeServices();
            LoadLanguages();
            SetupValidation();
        }

        public TourFormViewModel(Tour selectedTour)
        {
            SelectedTour = selectedTour;
            IsReadOnly = true;

            BasicInfo = new TourBasicInfo();
            Duration = new TourDuration();
            KeyPointsManager = new KeyPointsManager();
            StartTimesManager = new StartTimesManager();
            ImagePathsManager = new ImagePathsManager();

            InitializeCommands();
            InitializeServices();
            LoadLanguages();
            SetupValidation();
            PopulateFromTour(selectedTour);
        }

        private void InitializeCommands()
        {
            AddKeyPointCommand = new RelayCommand<object>(_ => KeyPointsManager.AddKeyPoint());
            AddStartTimeCommand = new RelayCommand<object>(_ => StartTimesManager.AddStartTime());
            AddImagePathCommand = new RelayCommand<object>(_ => ImagePathsManager.AddImagePath());
            BrowseImageCommand = new RelayCommand<object>(_ => ImagePathsManager.BrowseForImage());
            SaveCommand = new RelayCommand<object>(_ => Save());
            CancelCommand = new RelayCommand<object>(_ => Cancel());

        }

        private void InitializeServices()
        {
            _tourService = new TourService();
            _validationService = new ValidationService();
            _validationService.ValidationErrorOccurred += OnValidationError;
        }

        private void LoadLanguages()
        {
            Languages = new ObservableCollection<CultureInfo>(
                CultureInfo.GetCultures(CultureTypes.SpecificCultures));
            BasicInfo.SelectedLanguage = CultureInfo.GetCultureInfo("en-US");
        }

        private void SetupValidation()
        {
            BasicInfo.PropertyChanged += (s, e) =>
                _validationService.ValidateBasicInfo(BasicInfo, e.PropertyName);

            Duration.PropertyChanged += (s, e) =>
                _validationService.ValidateDuration(Duration, e.PropertyName);
        }

        private void PopulateFromTour(Tour tour)
        {
            BasicInfo.TourName = tour.Name;
            BasicInfo.City = tour.Location.City;
            BasicInfo.Country = tour.Location.Country;
            BasicInfo.Description = tour.Description;
            BasicInfo.Capacity = tour.Capacity.ToString();
            BasicInfo.SelectedLanguage = tour.Language;

            Duration.DurationHours = tour.Duration.Hours.ToString();
            Duration.DurationMinutes = tour.Duration.Minutes.ToString();

            foreach (var kp in tour.KeyPoints)
                KeyPointsManager.KeyPoints.Add(kp);
            foreach (var st in tour.StartTimes)
                StartTimesManager.StartTimes.Add(st);
            foreach (var ip in tour.ImagePaths)
                ImagePathsManager.ImagePaths.Add(ip);
        }

        private void Save()
        {
            if (!_validationService.ValidateAll(BasicInfo, Duration, KeyPointsManager, StartTimesManager))
                return;

            var tourData = CreateTourData();
            CreatedTour = _tourService.CreateTour(tourData);
            CloseRequested?.Invoke(true);
        }

        private TourCreationData CreateTourData()
        {
            return new TourCreationData
            {
                Name = BasicInfo.TourName,
                City = BasicInfo.City,
                Country = BasicInfo.Country,
                Description = BasicInfo.Description,
                Language = BasicInfo.SelectedLanguage,
                Capacity = int.Parse(BasicInfo.Capacity),
                DurationHours = int.Parse(Duration.DurationHours),
                DurationMinutes = int.Parse(Duration.DurationMinutes),
                KeyPoints = KeyPointsManager.KeyPoints.ToList(),
                StartTimes = StartTimesManager.StartTimes.ToList(),
                ImagePaths = ImagePathsManager.ImagePaths.ToList(),
                GuideId = GuideId
            };
        }

        private void Cancel()
        {
            CloseRequested?.Invoke(false);
        }

        private void OnValidationError(string fieldName, string errorMessage)
        {
            ValidationErrorOccurred?.Invoke(fieldName, errorMessage);
        }
    }
}