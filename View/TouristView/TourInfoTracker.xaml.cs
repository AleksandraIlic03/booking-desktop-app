using BookingApp.Model;
using BookingApp.Model.GuideModel;
using BookingApp.Model.TouristModel;
using BookingApp.Repository;
using BookingApp.Repository.GuideRepository;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace BookingApp.View.TouristView
{
    /// <summary>
    /// Interaction logic for TourInfoTracker.xaml
    /// </summary>
    public partial class TourInfoTracker : Window
    {
        private readonly TourExecutionRepository _executionRepository = new TourExecutionRepository();
        public ObservableCollection<KeyPoint> PastKeyPoints { get; set; } = new ObservableCollection<KeyPoint>();
        public ObservableCollection<KeyPoint> UpcomingKeyPoints { get; set; } = new ObservableCollection<KeyPoint>();

        public TourReservationDisplay SelectedTourReservation { get; set; }

        public TourInfoTracker(TourReservationDisplay tour)
        {
            DataContext = this;
            InitializeComponent();
            LoadKeyPoints();

        }

        private void LoadKeyPoints()
        {
            List<TourExecution> tourExecutions = _executionRepository.GetAll();
            tourExecutions = tourExecutions.Where(te => te.IsActive).ToList();
            foreach (var item in tourExecutions)
            {
                foreach (var keyPoint in item.VisitedKeyPoints)
                {
                    PastKeyPoints.Add(keyPoint);
                }
                foreach (var keyPoint in item.Tour.KeyPoints)
                {
                    if (!item.VisitedKeyPoints.Any(vkp => vkp.Order == keyPoint.Order))
                    {
                        UpcomingKeyPoints.Add(keyPoint);
                    }
                }
            }
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
