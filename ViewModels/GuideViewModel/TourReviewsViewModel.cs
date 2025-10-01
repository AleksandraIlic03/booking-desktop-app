using BookingApp.DTO.GuideDTO;
using BookingApp.Model.GuideModel;
using BookingApp.Model.TouristModel;
using BookingApp.Repository.TouristRepository;
using BookingApp.Utill;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows.Input;

namespace BookingApp.ViewModels
{
    public class TourReviewsViewModel : INotifyPropertyChanged, IKeyboardShortcuts
    {
        private readonly TourReviewRepository _reviewRepository;
        public string TitleText => $"{SelectedExecution.Tour.Name} - Reviews";
        public ObservableCollection<TourReview> Reviews { get; set; } = new();

        private TourReview _selectedReview;
        public TourReview SelectedReview
        {
            get => _selectedReview;
            set
            {
                _selectedReview = value;
                OnPropertyChanged(nameof(SelectedReview));

                ((RelayCommand<object>)MarkValidCommand).RaiseCanExecuteChanged();
                ((RelayCommand<object>)MarkInvalidCommand).RaiseCanExecuteChanged();
            }
        }

        public TourExecutionDTO SelectedExecution { get; set; }

        public ICommand MarkValidCommand { get; }
        public ICommand MarkInvalidCommand { get; }

        public TourReviewsViewModel(TourExecutionDTO execution)
        {
            _reviewRepository = new TourReviewRepository();
            SelectedExecution = execution;

            MarkValidCommand = new RelayCommand<object>(_ => MarkValid(), _ => SelectedReview != null && !SelectedReview.IsValid);
            MarkInvalidCommand = new RelayCommand<object>(_ => MarkInvalid(), _ => SelectedReview != null && SelectedReview.IsValid);

            LoadReviews();
        }

        private void LoadReviews()
        {
            Reviews.Clear();
            var tourReviews = _reviewRepository.GetByExecutionId(SelectedExecution.Id);
            foreach (var review in tourReviews)
            {
                Reviews.Add(review);
            }
        }

        private void MarkValid()
        {
            if (SelectedReview != null && !SelectedReview.IsValid)
            {
                SelectedReview.IsValid = true;
                _reviewRepository.Save(SelectedReview);
                LoadReviews();
            }
        }

        private void MarkInvalid()
        {
            if (SelectedReview != null && SelectedReview.IsValid)
            {
                SelectedReview.IsValid = false;
                _reviewRepository.Save(SelectedReview);
                LoadReviews();
            }
        }

        public void FocusListAndSelectFirst()
        {
            FocusListRequested?.Invoke();
        }

        public event PropertyChangedEventHandler PropertyChanged;
        public event Action FocusListRequested;
        protected void OnPropertyChanged(string propertyName)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

        public void ExecuteShortcut(Key key, ModifierKeys modifiers)
        {
            if (key == Key.I && modifiers == ModifierKeys.Control)
            {
                FocusListAndSelectFirst();
            }
            else if (key == Key.V && modifiers == ModifierKeys.Control)
            {
                MarkValidCommand.Execute(null);
            }
            else if (key == Key.B && modifiers == ModifierKeys.Control)
            {
                MarkInvalidCommand.Execute(null);
            }
        }
    }
}
