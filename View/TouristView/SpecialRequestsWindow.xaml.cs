using BookingApp.Converters;
using BookingApp.Model;
using BookingApp.Model.TouristModel;
using BookingApp.Model.OwnerModel;
using BookingApp.Repository.TouristRepository;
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
using BookingApp.DTO.TouristDTO;

namespace BookingApp.View.TouristView
{
    /// <summary>
    /// Interaction logic for SpecialRequestsWindow.xaml
    /// </summary>
    public partial class SpecialRequestsWindow : Window
    {
        public UserDTO LoggedInUser { get; set; }
        public ObservableCollection<SpecialTourRequestDTO> SpecialRequests { get; set; }
        private SpecialTourRequestRepository _repository = new SpecialTourRequestRepository();
        public SpecialTourRequestDTO SelectedRequest { get; set; }

        public SpecialRequestsWindow(UserDTO user)
        {
            InitializeComponent();
            DataContext = this;
            Title = "Special Tour Requests";
            SpecialRequests = new ObservableCollection<SpecialTourRequestDTO>(
                _repository.GetAll().Select(r => new SpecialTourRequestDTO(r))
            );
            UpdateRequests();
            LoggedInUser = user;
        }

        private void Home_Click(object sender, RoutedEventArgs e)
        {
            TouristHome touristHome = new TouristHome(LoggedInUser);
            touristHome.Show();
            Close();
        }

        private void Notifications_Click(object sender, RoutedEventArgs e)
        {
            TouristNotificationWindow notificationWindow = new TouristNotificationWindow();
            notificationWindow.Show();
        }

        private void RequestTour_Click(object sender, RoutedEventArgs e)
        {
            SpecialRequestForm specialRequestForm = new SpecialRequestForm(LoggedInUser);
            specialRequestForm.Owner = this;
            specialRequestForm.ShowDialog();
        }

        public void UpdateRequests()
        {
            SpecialRequests.Clear();
            foreach (var request in _repository.GetAll())
            {
                if(request.EarliestDate <= DateTime.Now.AddHours(48) && request.Status == Model.TouristModel.RequestStatus.Pending)
                {
                    request.Status = Model.TouristModel.RequestStatus.Invalid;
                    _repository.Update(request);
                }
                SpecialRequests.Add(new SpecialTourRequestDTO(request));
            }
        }
    }
}
