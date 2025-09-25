using BookingApp.DTO.GuideDTO;
using BookingApp.Model.GuideModel;
using BookingApp.Model.TouristModel;
using BookingApp.Repository.GuideRepository;
using BookingApp.Repository.TouristRepository;
using BookingApp.Service.GuideService;
using BookingApp.Utill;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Threading;

namespace BookingApp.ViewModels
{
    public class TodayToursViewModel : INotifyPropertyChanged, IKeyboardShortcuts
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

        public ObservableCollection<TourDTO> TodayTours { get; set; } = new();
        public ICollectionView FilteredTours { get; set; }

        public ICommand StartTourCommand { get; }
        public ICommand FilterCommand { get; }

        public TodayToursViewModel()
        {
            _tourRepository = new TourRepository();
            _executionRepository = new TourExecutionRepository();
            _reservationRepository = new TourReservationRepository();

            StartTourCommand = new RelayCommand<object>(_ => ShowStartTourExecution());
            FilterCommand = new RelayCommand<string>(FilterTours);

            LoadTours();

            _timer = new DispatcherTimer();
            _timer.Interval = TimeSpan.FromSeconds(10);
            _timer.Tick += (s, e) => LoadTours();
            _timer.Start();
        }

        private void LoadTours()
        {
            var userTours = _tourRepository.GetByUser(GuideSession.LoggedInUser.ToUser())
                .Where(t => t.StartTimes.Any(dt => dt.Date == DateTime.Today
                    && dt >= DateTime.Now.AddMinutes(-30)
                    && !_executionRepository.IsFinished(t.Id, dt)));

            var tourDTOs = userTours
                .Select(t =>
                {
                    t.NextActiveStartTime = CalculateNextActiveStartTime(t);
                    return new TourDTO(t);
                })
                .ToList();

            TodayTours.Clear();
            foreach (var tourDTO in tourDTOs)
                TodayTours.Add(tourDTO);

            FilteredTours = CollectionViewSource.GetDefaultView(TodayTours);
            FilteredTours.SortDescriptions.Clear();
            FilteredTours.SortDescriptions.Add(
                new SortDescription(nameof(TourDTO.NextActiveStartTime), ListSortDirection.Ascending)
            );

            OnPropertyChanged(nameof(TodayTours));
            OnPropertyChanged(nameof(FilteredTours));
        }

        private DateTime? CalculateNextActiveStartTime(Tour tour)
        {
            DateTime toleranceTime = DateTime.Now.AddMinutes(-30);
            return tour.StartTimes
                .Where(dt => dt.Date == DateTime.Today && dt >= toleranceTime && !_executionRepository.IsFinished(tour.Id, dt))
                .OrderBy(dt => dt)
                .FirstOrDefault();
        }

        private void ShowStartTourExecution()
        {
            if (!IsTourSelected() || !HasReservations(SelectedTour)) return;

            var reservations = _reservationRepository.GetByTourId(SelectedTour.Id)
                .Where(r => r.ReservationDate == SelectedTour.NextActiveStartTime);

            var tourists = reservations.SelectMany(r => r.Tourists).ToList();
            AssignTouristIds(tourists);

            var startTime = FindStartTime(SelectedTour);

            var tourExecution = new TourExecution(SelectedTour.ToModel(), startTime)
            {
                Tourists = tourists
            };
            _executionRepository.Save(tourExecution);

            var tourExecutionDTO = new TourExecutionDTO(tourExecution);
            GuideSession.CurrentActiveExecution = tourExecutionDTO;

            StartTourRequested?.Invoke(tourExecutionDTO);
        }

        private bool IsTourSelected()
        {
            if (SelectedTour == null)
            {
                ShowMessage?.Invoke("Please select a tour.");
                return false;
            }
            return true;
        }

        private bool HasReservations(TourDTO tour)
        {
            var reservations = _reservationRepository.GetByTourId(tour.Id);
            if (!reservations.Any(r => r.ReservationDate == tour.NextActiveStartTime))
            {
                ShowMessage?.Invoke("Cannot start tour. No reservations for this tour.");
                return false;
            }
            return true;
        }

        private void AssignTouristIds(List<TouristInfo> tourists)
        {
            int idCounter = 0;
            foreach (var tourist in tourists)
                tourist.Id = idCounter++;
        }

        private DateTime FindStartTime(TourDTO tour)
        {
            return tour.StartTimes.FirstOrDefault(dt => dt == tour.NextActiveStartTime);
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

        public event Action<TourExecutionDTO> StartTourRequested;
        public event Action<string> ShowMessage;
        public event Action ExecutionsChanged;
        public event Action FocusListRequested;
        public event Action FocusFilterRequested;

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

        public void ExecuteShortcut(Key key, ModifierKeys modifiers)
        {
            if (key == Key.I && modifiers == ModifierKeys.Control)
            {
                FocusListAndSelectFirst();
            }
            else if (key == Key.F && modifiers == ModifierKeys.Control)
            {
                FocusFilter();
            }
            else if (key == Key.Enter && modifiers == ModifierKeys.Control)
            {
                StartTourCommand.Execute(null);
            }
        }
    }
}
