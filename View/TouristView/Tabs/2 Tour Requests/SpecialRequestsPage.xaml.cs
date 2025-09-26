using BookingApp.Converters;
using BookingApp.Model;
using BookingApp.Repository.TouristRepository;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using BookingApp.DTO.TouristDTO;
using BookingApp.View.TouristView.Tabs._2_Tour_Requests;

namespace BookingApp.View.TouristView
{
    public partial class SpecialRequestsPage : Page
    {
        public UserDTO LoggedInUser { get; set; }
        public ObservableCollection<SpecialTourRequestDTO> SpecialRequests { get; set; }
        public ObservableCollection<SimpleComplexTourDTO> ComplexRequests { get; set; }

        private SpecialTourRequestRepository _repository = new SpecialTourRequestRepository();
        public SpecialTourRequestDTO SelectedRequest { get; set; }

        public SpecialRequestsPage(UserDTO user)
        {
            InitializeComponent();
            DataContext = this;
            LoggedInUser = user;

            SpecialRequests = new ObservableCollection<SpecialTourRequestDTO>();
            ComplexRequests = new ObservableCollection<SimpleComplexTourDTO>();

            ComplexRequests.Add(new SimpleComplexTourDTO
            {
                Name = $"Your Tour 1",
                Status = "Pending",
                TimeOfTour = "/"
            });

            ComplexRequests.Add(new SimpleComplexTourDTO
            {
                Name = $"Your Tour 2",
                Status = "Approved",
                TimeOfTour = "16.10.2025 16:00"
            });



            UpdateRequests();
        }

        private void RequestTour_Click(object sender, RoutedEventArgs e)
        {
            SpecialRequestForm specialRequestForm = new SpecialRequestForm(LoggedInUser);
            specialRequestForm.Owner = Window.GetWindow(this);
            specialRequestForm.ShowDialog();
            UpdateRequests();
        }

        public void UpdateRequests()
        {
            SpecialRequests?.Clear();
            foreach (var request in _repository.GetAll())
            {
                if (request.EarliestDate <= DateTime.Now.AddHours(48) && request.Status == Model.TouristModel.RequestStatus.Pending)
                {
                    request.Status = Model.TouristModel.RequestStatus.Invalid;
                    _repository.Update(request);
                }
                SpecialRequests?.Add(new SpecialTourRequestDTO(request));
            }
        }

        private void ComplexTour_Click(object sender, RoutedEventArgs e)
        {
            ComplexTourRequestWindow window = new ComplexTourRequestWindow(this); // PROSLEĐUJEMO PAGE
            window.Owner = Window.GetWindow(this);
            window.ShowDialog();
        }

        private void Statistics_Click(object sender, RoutedEventArgs e)
        {
            StatisticsView window = new StatisticsView(); // PROSLEĐUJEMO PAGE
            window.Owner = Window.GetWindow(this);
            window.ShowDialog();
        }

        public void AddComplexTourRequest(int numberOfParts)
        {
            int nextNumber = ComplexRequests.Count + 1;
            var newRequest = new SimpleComplexTourDTO
            {
                Name = $"Your Tour {nextNumber}",
                Status = "Pending",
                TimeOfTour = "/"
            };

            ComplexRequests.Add(newRequest);
        }

        private void TrackStatus_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.DataContext is SpecialTourRequestDTO request)
            {
                // Ovde ide logika za praćenje statusa kompleksnog zahteva
            }
        }
    }

    public class SimpleComplexTourDTO
    {
        public string Name { get; set; }
        public string Status { get; set; }
        public string TimeOfTour { get; set; }
    }
}
