using BookingApp.DTO.GuideDTO;
using BookingApp.Model;
using BookingApp.Model.GuideModel;
using BookingApp.Repository;
using BookingApp.Repository.GuideRepository;
using BookingApp.ViewModels.TouristViewModel;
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
        public ObservableCollection<KeyPointDTO> PastKeyPoints { get; set; } = new ObservableCollection<KeyPointDTO>();
        public ObservableCollection<KeyPointDTO> UpcomingKeyPoints { get; set; } = new ObservableCollection<KeyPointDTO>();

        public TourDTO SelectedTour { get; set; }

        public TourReservationDisplay SelectedTourReservation { get; set; }

        public TourInfoTracker(TourReservationDisplay tour)
        {
            InitializeComponent();
            DataContext = this;
            SelectedTourReservation = tour;
            TourExecutionDTO? execution = _executionRepository.GetAll()
                .Select(te => new TourExecutionDTO(te))
                .FirstOrDefault(te => te.Id == SelectedTourReservation.ExecutionId);
            if (execution != null)
            {
                SelectedTour = new TourDTO(execution.Tour.ToModel());
            }
            if (!LoadKeyPoints())
            {
                throw new InvalidOperationException("Tour hasn't started yet");
            }
        }

        private bool LoadKeyPoints()
        {
            var item = _executionRepository.GetAll()
                .FirstOrDefault(te => te.Id == SelectedTourReservation.ExecutionId);
            if (item == null)
            {
                return false;
            }
            foreach (var keyPoint in item.VisitedKeyPoints)
            {
                PastKeyPoints.Add(new KeyPointDTO(keyPoint));
            }
            foreach (var keyPoint in item.Tour.KeyPoints)
            {
                if (!item.VisitedKeyPoints.Any(vkp => vkp.Order == keyPoint.Order))
                {
                    UpcomingKeyPoints.Add(new KeyPointDTO(keyPoint));
                }
            }
            return true;
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
