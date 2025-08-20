using BookingApp.Model;
using BookingApp.Model.GuideModel;
using BookingApp.Repository;
using BookingApp.Repository.GuideRepository;
using System;
using System.Collections.ObjectModel;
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
        public User LoggedInUser { get; set; }

        private readonly TourExecutionRepository _executionRepository;
        private readonly TourRepository _tourRepository;

        public TourExecution CurrentActiveExecution { get; set; }

        public GuideHomeView(User user)
        {
            InitializeComponent();
            SetStatusBarClock();
            LoggedInUser = user;
            _executionRepository = new TourExecutionRepository();
            _tourRepository = new TourRepository();

            DataContext = this;
            ChangeTab(0);
        }

        private void SetStatusBarClock()
        {
            this.dateAndTime.Content = DateTime.Now.ToString("HH:mm │ dd.MM.yyyy.");

            DispatcherTimer timer = new DispatcherTimer(new TimeSpan(0, 0, 1), DispatcherPriority.Normal, delegate
            {
                this.dateAndTime.Content = DateTime.Now.ToString("HH:mm │ dd.MM.yyyy.");
            }, this.Dispatcher);
        }
        private void ButtonScheduledTours(object sender, RoutedEventArgs e)
        {
            ChangeTab(0);
        }

        private void ButtonTodayTours(object sender, RoutedEventArgs e)
        {
            ChangeTab(1);
        }

        private void ButtonFinishedTours(object sender, RoutedEventArgs e)
        {
            ChangeTab(2);
        }

        public void ChangeTab(int tabNum)
        {
            switch (tabNum)
            {
                case 0: LoadScheduledToursTab(); break;
                case 1: LoadTodayToursTab(); break;
                case 2: LoadFinishedToursTab(); break;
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
            B0.Fill = new SolidColorBrush(Colors.Transparent);
            B1.Fill = new SolidColorBrush(Colors.Transparent);
            B2.Fill = new SolidColorBrush(Colors.Transparent);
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
            if (this.WindowState == WindowState.Maximized)
                this.WindowState = WindowState.Normal;
            else
                this.WindowState = WindowState.Maximized;
        }

        private void LoadScheduledToursTab()
        {
            SellectedTab.Content = new ScheduledToursView(LoggedInUser);
            ResetActiveButtons();
            B0.Fill = SelectedTabBrush();
        }

        private void LoadTodayToursTab()
        {
            ResetActiveButtons();
            B1.Fill = SelectedTabBrush();

            var execution = GetCurrentActiveExecution();

            if (execution != null)
            {
                var tour = _tourRepository.GetById(execution.Tour.Id);
                CurrentActiveExecution = execution;
                SellectedTab.Content = new ActiveTourView(LoggedInUser, execution, tour, this);
            }
            else
            {
                SellectedTab.Content = new TodayToursView(LoggedInUser, this);
            }
        }

        private void LoadFinishedToursTab()
        {
            SellectedTab.Content = new FinishedToursView(LoggedInUser, this);
            ResetActiveButtons();
            B2.Fill = SelectedTabBrush();
        }

        private SolidColorBrush SelectedTabBrush()
        {
            return new SolidColorBrush(Color.FromRgb(0, 131, 138));
        }

        private TourExecution GetCurrentActiveExecution()
        {
            return _executionRepository.GetAll().FirstOrDefault(ex => ex.IsActive && _tourRepository.GetById(ex.Tour.Id).GuideId == LoggedInUser.Id);
        }

    }
}
