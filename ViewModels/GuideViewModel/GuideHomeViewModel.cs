using BookingApp.DTO.GuideDTO;
using BookingApp.Model;
using BookingApp.Repository.GuideRepository;
using BookingApp.Service.GuideService;
using BookingApp.Utill;
using BookingApp.View;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;

namespace BookingApp.ViewModels
{
    public class GuideHomeViewModel
    {
        private readonly TourExecutionRepository _executionRepository;
        private readonly TourRepository _tourRepository;
        private readonly DispatcherTimer _timer;

        public UserDTO LoggedInUser { get; }

        public string DateAndTime { get; private set; }
        public Brush B0Fill { get; private set; } = Brushes.Transparent;

        public ICommand ChangeTabCommand { get; }
        public ICommand LogOutCommand { get; }
        public ICommand MinimizeCommand { get; }
        public ICommand CloseCommand { get; }
        public ICommand ResizeCommand { get; }

        public event Action<int> OnTabChange;
        public event Action OnMinimize;
        public event Action OnClose;
        public event Action OnResize;

        public GuideHomeViewModel(UserDTO user)
        {
            LoggedInUser = user;
            GuideSession.LoggedInUser = user;

            _executionRepository = new TourExecutionRepository();
            _tourRepository = new TourRepository();

            ChangeTabCommand = new RelayCommand<object>(param =>
            {
                if (param != null && int.TryParse(param.ToString(), out int tabIndex))
                    ChangeTab(tabIndex);
            });

            LogOutCommand = new RelayCommand<object>(_ => LogOut());
            MinimizeCommand = new RelayCommand<object>(_ => OnMinimize?.Invoke());
            CloseCommand = new RelayCommand<object>(_ => OnClose?.Invoke());
            ResizeCommand = new RelayCommand<object>(_ => OnResize?.Invoke());

            _timer = new DispatcherTimer(TimeSpan.FromSeconds(1), DispatcherPriority.Normal, (s, e) => UpdateClock(), Dispatcher.CurrentDispatcher);
            UpdateClock();
        }

        private void UpdateClock()
        {
            DateAndTime = DateTime.Now.ToString("HH:mm │ dd.MM.yyyy.");
        }

        private void ChangeTab(int tabIndex)
        {
            ResetActiveButtons();

            if (tabIndex == 0)
            {
                B0Fill = SelectedTabBrush();
            }

            OnTabChange?.Invoke(tabIndex);
        }

        private void LogOut()
        {
            if (MessageBox.Show("Are you sure you want to log out?",
                "LOG OUT", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                new SignInForm().Show();
                OnClose?.Invoke();
            }
        }

        private void ResetActiveButtons()
        {
            B0Fill = Brushes.Transparent;
        }

        private SolidColorBrush SelectedTabBrush()
        {
            return new SolidColorBrush(Color.FromRgb(0, 131, 138));
        }

        public TourExecutionDTO GetCurrentActiveExecution()
        {
            var execution = _executionRepository.GetAll()
                .FirstOrDefault(ex => ex.IsActive && _tourRepository.GetById(ex.Tour.Id).GuideId == LoggedInUser.Id);

            return execution != null ? new TourExecutionDTO(execution) : null;
        }
    }
}
