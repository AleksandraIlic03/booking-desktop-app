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
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using BookingApp.DTO.TouristDTO;
using BookingApp.View.TouristView.Tabs._2_Tour_Requests;

namespace BookingApp.View.TouristView
{
    /// <summary>
    /// Interaction logic for SpecialRequestsPage.xaml
    /// </summary>
    public partial class SpecialRequestsPage : Page
    {
        public UserDTO LoggedInUser { get; set; }
        public ObservableCollection<SpecialTourRequestDTO> SpecialRequests { get; set; }
        public ObservableCollection<SpecialTourRequestDTO> ComplexRequests { get; set; }
        private SpecialTourRequestRepository _repository = new SpecialTourRequestRepository();
        public SpecialTourRequestDTO SelectedRequest { get; set; }

        public SpecialRequestsPage(UserDTO user)
        {
            InitializeComponent();
            DataContext = this;
            SpecialRequests = new ObservableCollection<SpecialTourRequestDTO>(
                _repository.GetAll().Select(r => new SpecialTourRequestDTO(r))
            );
            UpdateRequests();
            LoggedInUser = user;
        }

        private void RequestTour_Click(object sender, RoutedEventArgs e)
        {
            SpecialRequestForm specialRequestForm = new SpecialRequestForm(LoggedInUser);
            specialRequestForm.Owner = Window.GetWindow(this);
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

        private void ComplexTour_Click(object sender, RoutedEventArgs e)
        {
            ComplexTourRequestWindow window = new ComplexTourRequestWindow();
            window.Owner = Window.GetWindow(this);
            window.ShowDialog();
        }
    }
}
