using BookingApp.DTO.GuideDTO;
using BookingApp.DTO.TouristDTO;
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

namespace BookingApp.View
{
    public partial class RemoveTouristView : Window
    {
        public ObservableCollection<TouristInfoDTO> TouristsInKeyPoint { get; set; }
        private readonly TourExecutionDTO Execution;
        private readonly KeyPointDTO lastChecked;
        private readonly TourExecutionRepository _executionRepository;
        public TouristInfoDTO SelectedTourist { get; set; }

        public RemoveTouristView(TourExecutionDTO execution, KeyPointDTO keyPoint)
        {
            InitializeComponent();
            DataContext = this;
            lastChecked = keyPoint;
            Execution = execution;
            _executionRepository = new TourExecutionRepository();

            TouristsInKeyPoint = new ObservableCollection<TouristInfoDTO>(
                Execution.TouristAttendances
                    .Where(ta => ta.JoinedAt.Order == lastChecked.Order)
                    .Select(ta => ta.Tourist)
                    .ToList()
            );
        }

        private void RemoveButton_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedTourist == null)
            {
                MessageBox.Show("Please select a tourist to remove.");
                return;
            }

            var attendanceToRemove = Execution.TouristAttendances
                .FirstOrDefault(ta => ta.Tourist.Id == SelectedTourist.Id && ta.JoinedAt.Order == lastChecked.Order);

            if (attendanceToRemove != null)
            {
                Execution.TouristAttendances.Remove(attendanceToRemove);
                TouristsInKeyPoint.Remove(SelectedTourist);
                _executionRepository.Save(Execution.ToModel());
            }
            this.DialogResult = true;
            Close();
        }
    }
}
