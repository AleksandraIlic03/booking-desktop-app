using BookingApp.DTO.GuideDTO;
using BookingApp.Model;
using BookingApp.Repository.GuideRepository;
using BookingApp.Service.GuideService;
using BookingApp.Utill;
using BookingApp.View;
using System;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;

namespace BookingApp.ViewModels
{
    public class GuideHomeViewModel : INotifyPropertyChanged
    {
        private readonly TourExecutionRepository _executionRepository;
        private readonly TourRepository _tourRepository;
        private readonly DispatcherTimer _timer;
        public IDemoCapable CurrentDemoTarget { get; set; }

        public UserDTO LoggedInUser { get; }

        public string DateAndTime { get; private set; }

        private SolidColorBrush _tab0Brush;
        private SolidColorBrush _tab1Brush;

        public SolidColorBrush Tab0Brush
        {
            get => _tab0Brush;
            private set { _tab0Brush = value; OnPropertyChanged(nameof(Tab0Brush)); }
        }

        public SolidColorBrush Tab1Brush
        {
            get => _tab1Brush;
            private set { _tab1Brush = value; OnPropertyChanged(nameof(Tab1Brush)); }
        }

        public ICommand ChangeTabCommand { get; }
        public ICommand LogOutCommand { get; }
        public ICommand MinimizeCommand { get; }
        public ICommand CloseCommand { get; }
        public ICommand ResizeCommand { get; }

        public RelayCommand<object> OpenReportDialogCommand { get; }
        public RelayCommand<object> StartDemoCommand { get; }

        private DemoModeService _demoService;
        private bool _isDemoRunning = false;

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
            OpenReportDialogCommand = new RelayCommand<object>(OpenReportDialog);

            _demoService = new DemoModeService(this);
            StartDemoCommand = new RelayCommand<object>(_ =>
            {
                if (_isDemoRunning)
                {
                    _demoService.StopDemo();
                    _isDemoRunning = false;
                }
                else
                {
                    _demoService.StartDemo();
                    _isDemoRunning = true;
                }
            });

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
                Tab0Brush = SelectedTabBrush();
            }
            if (tabIndex == 1)
            {
                Tab1Brush = SelectedTabBrush();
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
            Tab0Brush = Brushes.Transparent;
            Tab1Brush = Brushes.Transparent;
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

        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private void OpenReportDialog(object obj)
        {
            var window = new ReportDialogView(new TourRepository());
            window.ShowDialog();
        }
    }
}
