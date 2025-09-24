using BookingApp.DTO.GuideDTO;
using BookingApp.Model;
using BookingApp.Model.TouristModel;
using BookingApp.Repository.GuideRepository;
using BookingApp.Service.GuideService;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;

namespace BookingApp.View
{
    public partial class GuideHomeView : Window
    {
        private readonly TourExecutionRepository _executionRepository;
        private readonly TourRepository _tourRepository;

        public GuideHomeView(UserDTO user)
        {
            InitializeComponent();
            SetStatusBarClock();
            GuideSession.LoggedInUser = user;
            _executionRepository = new TourExecutionRepository();
            _tourRepository = new TourRepository();
            Navigator.Initialize(MainFrame);

            DataContext = this;
            ChangeTab(0);
        }

        private void SetStatusBarClock()
        {
            UpdateClock();

            var timer = new DispatcherTimer(new TimeSpan(0, 0, 1), DispatcherPriority.Normal,
                (s, e) => UpdateClock(), this.Dispatcher);
        }

        private void UpdateClock()
        {
            this.dateAndTime.Content = DateTime.Now.ToString("HH:mm │ dd.MM.yyyy.");
        }

        private void HandleTabButtonClick(object sender, RoutedEventArgs e)
        {
            if (sender is Button { Tag: string tag } && int.TryParse(tag, out int tabIndex))
            {
                ChangeTab(tabIndex);
            }
        }

        public void ChangeTab(int tabNum)
        {
            var tabActions = new Action[]
            {
                LoadToursTab
            };

            if (tabNum >= 0 && tabNum < tabActions.Length)
            {
                tabActions[tabNum]();
            }
        }
        private void ButtonLogOut(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to log out?",
                "LOG OUT", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                new SignInForm().Show();
                this.Close();
            }
        }
        private void ResetActiveButtons()
        {
            var buttons = new[] { B0 };
            foreach (var button in buttons)
            {
                button.Fill = new SolidColorBrush(Colors.Transparent);
            }
        }
        private void TitleBar_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton == MouseButton.Left)
                this.DragMove();
        }

        public void ButtonMinimize(object sender, RoutedEventArgs e)
        {
            this.WindowState = WindowState.Minimized;
        }

        public void ButtonClose(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        public void ButtonResize(object sender, RoutedEventArgs e)
        {
            this.WindowState = this.WindowState == WindowState.Maximized
                ? WindowState.Normal
                : WindowState.Maximized;
        }

        private void LoadToursTab()
        {
            MenuFrame.Navigate(new ToursMenuView());
            ResetActiveButtons();
            B0.Fill = SelectedTabBrush();
        }

        private SolidColorBrush SelectedTabBrush()
        {
            return new SolidColorBrush(Color.FromRgb(0, 131, 138));
        }

        private TourExecutionDTO GetCurrentActiveExecution()
        {
            var execution = _executionRepository.GetAll().FirstOrDefault(ex => ex.IsActive && _tourRepository.GetById(ex.Tour.Id).GuideId == GuideSession.LoggedInUser.Id);
            if (execution != null)
                return new TourExecutionDTO(execution);

            return null;
        }

    }
}
