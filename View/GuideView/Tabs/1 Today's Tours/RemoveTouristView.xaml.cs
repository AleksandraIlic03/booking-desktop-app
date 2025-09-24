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
            var selectedTourists = TouristDataGrid.SelectedItems.Cast<TouristInfoDTO>().ToList();

            if (selectedTourists == null || selectedTourists.Count == 0)
            {
                MessageBox.Show("Please select one or more tourists to remove.");
                return;
            }

            foreach (var tourist in selectedTourists)
            {
                var attendanceToRemove = Execution.TouristAttendances
                    .FirstOrDefault(ta => ta.Tourist.Id == tourist.Id && ta.JoinedAt.Order == lastChecked.Order);

                if (attendanceToRemove != null)
                {
                    Execution.TouristAttendances.Remove(attendanceToRemove);
                    TouristsInKeyPoint.Remove(tourist);
                }
            }

            _executionRepository.Save(Execution.ToModel());

            this.DialogResult = true;
            Close();
        }

        private void RemoveAllButton_Click(object sender, RoutedEventArgs e)
        {
            if (TouristsInKeyPoint.Count == 0)
            {
                MessageBox.Show("There are no tourists to remove.");
                return;
            }

            var attendancesToRemove = Execution.TouristAttendances
                .Where(ta => ta.JoinedAt.Order == lastChecked.Order)
                .ToList();

            foreach (var attendance in attendancesToRemove)
            {
                Execution.TouristAttendances.Remove(attendance);
            }

            TouristsInKeyPoint.Clear();

            _executionRepository.Save(Execution.ToModel());

            this.DialogResult = true;
            Close();
        }
    }
}
