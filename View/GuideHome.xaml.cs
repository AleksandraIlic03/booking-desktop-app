using BookingApp.Model;
using BookingApp.Repository;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace BookingApp.View
{
    public partial class GuideHome : Window
    {
        public static ObservableCollection<Tour> Tours { get; set; } = new();
        public static ObservableCollection<Tour> TodayTours { get; set; } = new();
        public Tour SelectedTour { get; set; }
        public Guide LoggedInGuide { get; set; }

        private readonly TourRepository _repository;

        public GuideHome(Guide guide)
        {
            InitializeComponent();
            DataContext = this;
            LoggedInGuide = guide;
            _repository = new TourRepository();
            Tours = new ObservableCollection<Tour>(_repository.GetByGuide(guide));
            foreach (var t in Tours)
            {
                if (t.StartTimes.Any(dt => dt.Date == DateTime.Today))
                {
                    TodayTours.Add(t);
                }
            }
        }

        private void ShowCreateTourForm(object sender, RoutedEventArgs e)
        {
            TourForm createTourForm = new TourForm(LoggedInGuide.Id);
            createTourForm.Show();
        }

        private void ShowViewTourForm(object sender, RoutedEventArgs e)
        {
            if (SelectedTour != null)
            {
                TourForm viewTourForm = new TourForm(SelectedTour);
                viewTourForm.Show();
            }
        }

        private void MainTabs_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (e.Source is TabControl)
            {
                SelectedTour = null;

                dgTours.SelectedItem = null;
                dgTodayTours.SelectedItem = null;
            }
        }
    }
}
