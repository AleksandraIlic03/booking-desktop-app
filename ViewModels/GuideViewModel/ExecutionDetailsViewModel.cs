using BookingApp.DTO.GuideDTO;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows.Media;

namespace BookingApp.ViewModel
{
    public class ExecutionDetailsViewModel : INotifyPropertyChanged
    {
        public TourExecutionDTO Execution { get; set; }

        public ObservableCollection<KeyPointDisplay> KeyPoints { get; set; }

        public ExecutionDetailsViewModel(TourExecutionDTO execution)
        {
            Execution = execution;

            KeyPoints = new ObservableCollection<KeyPointDisplay>(
                execution.Tour.KeyPoints.Select(kp => new KeyPointDisplay
                {
                    Name = kp.Name,
                    Fill = execution.VisitedKeyPoints != null && execution.VisitedKeyPoints.Any(vkp => vkp.Name == kp.Name)
                           ? Brushes.Lime
                           : Brushes.Red
                })
            );
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    public class KeyPointDisplay
    {
        public string Name { get; set; }
        public Brush Fill { get; set; }
    }
}
