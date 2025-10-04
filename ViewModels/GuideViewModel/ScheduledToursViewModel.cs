using BookingApp.DTO.GuideDTO;
using BookingApp.Model.GuideModel;
using BookingApp.Repository.GuideRepository;
using BookingApp.Repository.TouristRepository;
using BookingApp.Service.GuideService;
using BookingApp.Utill;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Threading;

namespace BookingApp.ViewModels
{
    public class ScheduledToursViewModel : INotifyPropertyChanged, IKeyboardShortcuts, IDemoCapable
    {
        private readonly TourRepository _tourRepository;
        private readonly TourExecutionRepository _executionRepository;
        private readonly TourReservationRepository _reservationRepository;

        private readonly DispatcherTimer _timer;

        private TourDTO _selectedTour;
        public TourDTO SelectedTour
        {
            get => _selectedTour;
            set { _selectedTour = value; OnPropertyChanged(nameof(SelectedTour)); }
        }

        public ObservableCollection<TourDTO> ScheduledTours { get; set; } = new();
        public ICollectionView FilteredTours { get; set; }

        public ICommand CreateTourCommand { get; }
        public ICommand CancelStartTimeCommand { get; }
        public ICommand DeleteTourCommand { get; }
        public ICommand FilterCommand { get; }
        public ICommand ShowTourDetailsCommand { get; }

        public event Action<TourDTO> ShowTourDetailsRequested;
        public event Action<string> ShowMessage;
        public event Action ExecutionsChanged;
        public event Action FocusListRequested;
        public event Action FocusFilterRequested;

        public ScheduledToursViewModel()
        {
            _tourRepository = new TourRepository();
            _executionRepository = new TourExecutionRepository();
            _reservationRepository = new TourReservationRepository();

            CreateTourCommand = new RelayCommand<object>(_ => CreateTour());
            CancelStartTimeCommand = new RelayCommand<object>(_ => CancelStartTime());
            DeleteTourCommand = new RelayCommand<object>(_ => DeleteTour());
            FilterCommand = new RelayCommand<string>(FilterTours);
            ShowTourDetailsCommand = new RelayCommand<object>(_ =>
            {
                if (SelectedTour != null)
                    ShowTourDetailsRequested?.Invoke(SelectedTour);
            });

            LoadTours();

            _timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(10) };
            _timer.Tick += (s, e) => LoadTours();
            _timer.Start();
        }

        private void LoadTours()
        {
            var userTours = _tourRepository.GetByUser(GuideSession.LoggedInUser.ToUser())
                .Where(t => t.StartTimes.LastOrDefault() >= DateTime.Now);

            var tourDTOs = userTours
                .Select(t =>
                {
                    t.NextActiveStartTime = CalculateNextActiveStartTime(t);
                    return new TourDTO(t);
                })
                .ToList();

            ScheduledTours.Clear();
            foreach (var t in tourDTOs)
                ScheduledTours.Add(t);

            FilteredTours = CollectionViewSource.GetDefaultView(ScheduledTours);
            FilteredTours.SortDescriptions.Clear();
            FilteredTours.SortDescriptions.Add(new SortDescription(nameof(TourDTO.NextActiveStartTime), ListSortDirection.Ascending));

            OnPropertyChanged(nameof(ScheduledTours));
            OnPropertyChanged(nameof(FilteredTours));
        }

        private DateTime? CalculateNextActiveStartTime(Tour tour)
        {
            return tour.StartTimes
                .Where(dt => !_executionRepository.IsFinished(tour.Id, dt))
                .OrderBy(dt => dt)
                .FirstOrDefault();
        }

        private void CreateTour()
        {
            var createTourForm = new View.TourFormView();
            if (createTourForm.ShowDialog() == true)
                LoadTours();
        }

        private void CancelStartTime()
        {
            if (SelectedTour == null) return;

            var now = DateTime.Now;
            var cancellableStartTimes = SelectedTour.StartTimes
                .Where(startTime => (startTime - now).TotalHours >= 48).ToList();

            if (!cancellableStartTimes.Any())
            {
                ShowMessage?.Invoke("No appointments can be cancelled. Only appointments 48+ hours away can be cancelled.");
                return;
            }

            var cancelWindow = new View.CancelTourView(SelectedTour);
            cancelWindow.ShowDialog();
            LoadTours();
        }

        private void DeleteTour()
        {
            if (SelectedTour == null) return;

            ShowMessage?.Invoke($"Are you sure you want to delete the tour '{SelectedTour.Name}'? This action cannot be undone.");
            _tourRepository.Delete(SelectedTour.ToModel());

            var reservations = _reservationRepository.GetByTourId(SelectedTour.Id);
            foreach (var r in reservations)
                _reservationRepository.Delete(r);

            LoadTours();
        }

        private void FilterTours(string filterText)
        {
            filterText = filterText?.ToLower() ?? "";
            if (string.IsNullOrWhiteSpace(filterText))
            {
                FilteredTours.Filter = null;
            }
            else
            {
                FilteredTours.Filter = obj =>
                {
                    if (obj is TourDTO tour)
                    {
                        return tour.Name.ToLower().Contains(filterText) ||
                               tour.Location.City.ToLower().Contains(filterText) ||
                               tour.Location.Country.ToLower().Contains(filterText) ||
                               tour.Language.EnglishName.Split('(')[0].Trim().ToLower().Contains(filterText);
                    }
                    return false;
                };
            }
            FilteredTours.Refresh();
            ExecutionsChanged?.Invoke();
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

        public void FocusListAndSelectFirst()
        {
            FocusListRequested?.Invoke();
        }
        public void FocusFilter()
        {
            FocusFilterRequested?.Invoke();
        }

        public async Task RunDemoStep()
        {
            if (ScheduledTours.Any())
            {
                SelectedTour = ScheduledTours.First();
                ShowTourDetailsRequested?.Invoke(SelectedTour);
                await Task.Delay(1000);
            }
        }

        public void ExecuteShortcut(Key key, ModifierKeys modifiers)
        {
            if (key == Key.N && modifiers == ModifierKeys.Control)
            {
                CreateTourCommand.Execute(null);
            }
            else if (key == Key.Enter && modifiers == ModifierKeys.None)
            {
                ShowTourDetailsCommand.Execute(null);
            }
            else if (key == Key.I && modifiers == ModifierKeys.Control)
            {
                FocusListAndSelectFirst();
            }
            else if (key == Key.Delete && modifiers == ModifierKeys.None)
            {
                CancelStartTimeCommand.Execute(null);
            }
            else if (key == Key.F && modifiers == ModifierKeys.Control)
            {
                FocusFilter();
            }
        }
    }
}
