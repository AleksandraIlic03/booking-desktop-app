using BookingApp.DTO.GuideDTO;
using BookingApp.Repository.GuideRepository;
using BookingApp.Service.GuideService;
using BookingApp.Utill;
using System.ComponentModel;
using System.Linq;
using System.Windows.Media;

namespace BookingApp.ViewModels
{
    public class RequestsMenuViewModel : INotifyPropertyChanged
    {
        private SolidColorBrush _tab0Brush;
        private SolidColorBrush _tab1Brush;
        private SolidColorBrush _tab2Brush;

        public RelayCommand<object> ChangeTabCommand { get; }

        public SolidColorBrush Tab0Brush
        {
            get => _tab0Brush;
            private set { _tab0Brush = value; OnPropertyChanged(nameof(Tab0Brush)); }
        }

        public SolidColorBrush Tab1Brush
        {
            get => _tab1Brush;
            private set { _tab1Brush = value; OnPropertyChanged(nameof(Tab1Brush)); }
        }

        public SolidColorBrush Tab2Brush
        {
            get => _tab2Brush;
            private set { _tab2Brush = value; OnPropertyChanged(nameof(Tab2Brush)); }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        public RequestsMenuViewModel()
        {
            ChangeTabCommand = new RelayCommand<object>(ChangeTab);

            ResetActiveButtons();
            Tab0Brush = SelectedTabBrush();

            Navigator.Navigate(new View.NormalRequestsView());
        }

        private void ChangeTab(object param)
        {
            int tabNum = 0;
            if (param is string s && int.TryParse(s, out int parsed))
                tabNum = parsed;
            else if (param is int i)
                tabNum = i;

            ResetActiveButtons();

            switch (tabNum)
            {
                case 0:
                    Tab0Brush = SelectedTabBrush();
                    Navigator.Navigate(new View.NormalRequestsView());
                    break;

                case 1:
                    Tab1Brush = SelectedTabBrush();
                    Navigator.Navigate(new View.ComplexRequestsView());
                    break;

                case 2:
                    Tab2Brush = SelectedTabBrush();
                    Navigator.Navigate(new View.RequestStatisticsView());
                    break;
            }
        }

        private void ResetActiveButtons()
        {
            Tab0Brush = new SolidColorBrush(Colors.Transparent);
            Tab1Brush = new SolidColorBrush(Colors.Transparent);
            Tab2Brush = new SolidColorBrush(Colors.Transparent);
        }

        private SolidColorBrush SelectedTabBrush()
        {
            return new SolidColorBrush(Color.FromRgb(0, 131, 138));
        }

        private void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
