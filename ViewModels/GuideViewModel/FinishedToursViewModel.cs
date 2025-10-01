using BookingApp.DTO.GuideDTO;
using BookingApp.Repository.GuideRepository;
using BookingApp.Repository.TouristRepository;
using BookingApp.Service.GuideService;
using BookingApp.Utill;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows.Data;
using System.Windows.Input;

namespace BookingApp.ViewModels
{
    public class FinishedToursViewModel : INotifyPropertyChanged, IKeyboardShortcuts
    {
        private readonly TourRepository _tourRepository;
        private readonly TourExecutionRepository _executionRepository;
        private readonly TourReviewRepository _reviewRepository;

        private TourExecutionDTO _selectedExecution;
        public TourExecutionDTO SelectedExecution
        {
            get => _selectedExecution;
            set { _selectedExecution = value; OnPropertyChanged(nameof(SelectedExecution)); }
        }

        public ObservableCollection<TourDTO> FinishedTours { get; set; } = new();
        public ObservableCollection<TourExecutionDTO> FinishedExecutions { get; set; } = new();
        public ICollectionView FilteredExecutions { get; set; }

        public ICommand ShowReviewsCommand { get; }
        public ICommand ShowStatsCommand { get; }
        public ICommand FilterByYearCommand { get; }
        public ICommand SearchCommand { get; }

        public ObservableCollection<string> Years { get; set; } = new();
        private string _selectedYear = "All Time";
        public string SelectedYear
        {
            get => _selectedYear;
            set { _selectedYear = value; OnPropertyChanged(nameof(SelectedYear)); FilterByYear(); }
        }

        public FinishedToursViewModel()
        {
            _tourRepository = new TourRepository();
            _executionRepository = new TourExecutionRepository();
            _reviewRepository = new TourReviewRepository();

            ShowReviewsCommand = new RelayCommand<object>(_ => ShowReviews());
            ShowStatsCommand = new RelayCommand<object>(_ => ShowStats());
            SearchCommand = new RelayCommand<string>(FilterBySearch);

            LoadFinishedTours();
            InitializeYearFilter();
        }

        private void LoadFinishedTours()
        {
            var userTours = _tourRepository.GetByUser(GuideSession.LoggedInUser.ToUser());
            var userTourIds = userTours.Select(t => t.Id).ToHashSet();

            var executions = _executionRepository
                .GetFinished()
                .Where(e => userTourIds.Contains(e.Tour.Id))
                .Select(e => new TourExecutionDTO(e))
                .OrderByDescending(e => e.TouristAttendances.Count)
                .ToList();

            FinishedExecutions.Clear();
            foreach (var exe in executions)
                FinishedExecutions.Add(exe);

            FinishedTours.Clear();
            foreach (var t in userTours.Where(t => FinishedExecutions.Any(e => e.Tour.Id == t.Id)))
                FinishedTours.Add(new TourDTO(t));

            FilteredExecutions = CollectionViewSource.GetDefaultView(FinishedExecutions);
        }

        private void InitializeYearFilter()
        {
            Years.Clear();
            Years.Add("All Time");

            var years = _executionRepository
                .GetFinished()
                .Where(e => e.Tour.GuideId == GuideSession.LoggedInUser.Id)
                .Select(e => e.StartTime.Year)
                .Distinct()
                .OrderByDescending(y => y);

            foreach (var y in years)
                Years.Add(y.ToString());

            SelectedYear = "All Time";
        }

        private void FilterByYear()
        {
            var all = _executionRepository
                .GetFinished()
                .Where(e => e.Tour.GuideId == GuideSession.LoggedInUser.Id)
                .Select(e => new TourExecutionDTO(e));

            if (SelectedYear != "All Time" && int.TryParse(SelectedYear, out int year))
                all = all.Where(e => e.StartTime.Year == year);

            FinishedExecutions.Clear();
            foreach (var e in all.OrderByDescending(e => e.TouristAttendances.Count))
                FinishedExecutions.Add(e);

            FilteredExecutions.Refresh();
            ExecutionsChanged?.Invoke();
        }

        private void FilterBySearch(string filterText)
        {
            filterText = filterText?.ToLower() ?? "";
            if (string.IsNullOrWhiteSpace(filterText))
                FilteredExecutions.Filter = null;
            else
            {
                FilteredExecutions.Filter = obj =>
                {
                    if (obj is TourExecutionDTO exe)
                    {
                        return exe.Tour.Name.ToLower().Contains(filterText)
                               || exe.Tour.Location.City.ToLower().Contains(filterText)
                               || exe.Tour.Location.Country.ToLower().Contains(filterText)
                               || exe.Tour.Language.EnglishName.Split('(')[0].Trim().ToLower().Contains(filterText);
                    }
                    return false;
                };
            }
            FilteredExecutions.Refresh();
            ExecutionsChanged?.Invoke();
        }

        private void ShowReviews()
        {
            if (SelectedExecution == null)
            {
                ShowMessage?.Invoke("Please select a tour.");
                return;
            }

            var reviews = _reviewRepository.GetByExecutionId(SelectedExecution.Id);
            if (!reviews.Any())
            {
                ShowMessage?.Invoke("No reviews for this tour.");
                return;
            }

            ShowReviewsRequested?.Invoke(SelectedExecution);
        }

        private void SelectPreviousYear()
        {
            if (Years.Count <= 1) return;
            int index = Years.IndexOf(SelectedYear);
            if (index > 0)
                SelectedYear = Years[index - 1];
        }

        private void SelectNextYear()
        {
            if (Years.Count <= 1) return;
            int index = Years.IndexOf(SelectedYear);
            if (index < Years.Count - 1)
                SelectedYear = Years[index + 1];
        }

        private void ShowStats()
        {
            if (SelectedExecution == null) return;
            ShowStatsRequested?.Invoke(SelectedExecution);
        }

        public event Action<string> ShowMessage;
        public event Action<TourExecutionDTO> ShowReviewsRequested;
        public event Action<TourExecutionDTO> ShowStatsRequested;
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
            else if (key == Key.R && modifiers == ModifierKeys.Control)
            {
                ShowReviewsCommand.Execute(null);
            }
            else if (key == Key.T && modifiers == ModifierKeys.Control)
            {
                ShowStatsCommand.Execute(null);
            }
            else if (key == Key.Left && modifiers == ModifierKeys.Control)
            {
                SelectPreviousYear();
            }
            else if (key == Key.Right && modifiers == ModifierKeys.Control)
            {
                SelectNextYear();
            }
        }
    }
}
