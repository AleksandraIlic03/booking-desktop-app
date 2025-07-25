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
using BookingApp.Model;
using BookingApp.Model.GuideModel;
using BookingApp.Model.TouristModel;
using BookingApp.Repository;
using BookingApp.Repository.GuideRepository;
using BookingApp.Repository.TouristRepository;

namespace BookingApp.View
{
    /// <summary>
    /// Interaction logic for MyTourReservations.xaml
    /// </summary>
    public partial class MyTourReservations : Window
    {
        public ObservableCollection<Model.TourReservation> Reservations { get; set; }
        public ObservableCollection<TourReservationDisplay> ReservationsDisplay { get; set; }
        public ObservableCollection<TourExecution> PastTours { get; set; }

        private readonly TourReservationRepository _reservationRepository;
        private readonly TourRepository _tourRepository;
        private readonly TourExecutionRepository _tourExecutionRepository;
        public Model.TourReservation SelectedReservation { get; set; }
        public TourExecution SelectedTourExecution { get; set; }

        List<Tour> Tours { get; set; }




        public MyTourReservations()
        {
            InitializeComponent();
            Title = "My Tour Reservations";
            DataContext = this;
            _reservationRepository = new TourReservationRepository();
            _tourRepository = new TourRepository();
            _tourExecutionRepository = new TourExecutionRepository();
            Tours = _tourRepository.GetAll();
            Reservations = new ObservableCollection<Model.TourReservation>(_reservationRepository.GetAll());
            ReservationsDisplay = new ObservableCollection<TourReservationDisplay>(
                Reservations.Select(r => new TourReservationDisplay
                {
                    Name = Tours.FirstOrDefault(t => t.Id == r.TourId)?.Name ?? "Unknown Tour",
                    Location = Tours.FirstOrDefault(t => t.Id == r.TourId)?.Location.ToString() ?? "Unknown Location",
                    Length = Tours.FirstOrDefault(t => t.Id == r.TourId).Duration,
                    Date = r.ReservationDate.Date,
                    Time = r.ReservationDate.TimeOfDay.ToString(@"hh\:mm"),
                }));

            PastTours = new ObservableCollection<TourExecution>(_tourExecutionRepository.GetAll()
                .Where(te => te.IsFinished));
        }

        private void Rating_Click(object sender, RoutedEventArgs e)
        {
            TourRatingForm ratingForm = new TourRatingForm(SelectedTourExecution);
            ratingForm.ShowDialog();
        }
    }
}
