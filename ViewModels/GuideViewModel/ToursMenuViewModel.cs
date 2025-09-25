using BookingApp.DTO.GuideDTO;
using BookingApp.Repository.GuideRepository;
using BookingApp.Service.GuideService;
using BookingApp.Utill;
using System;
using System.ComponentModel;
using System.Linq;
using System.Windows.Media;

namespace BookingApp.ViewModels
{
    public class ToursMenuViewModel : INotifyPropertyChanged
    {
        private readonly TourExecutionRepository _executionRepository;
        private readonly TourRepository _tourRepository;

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

        public ToursMenuViewModel()
        {
            _executionRepository = new TourExecutionRepository();
            _tourRepository = new TourRepository();

            ChangeTabCommand = new RelayCommand<object>(ChangeTab);

            // inicijalno stanje boja
            ResetActiveButtons();
            Tab0Brush = SelectedTabBrush();

            // odmah prikaži prvi tab
            Navigator.Navigate(new View.ScheduledToursView());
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
                    Navigator.Navigate(new View.ScheduledToursView());
                    break;

                case 1:
                    Tab1Brush = SelectedTabBrush();
                    var execution = GetCurrentActiveExecution();

                    if (execution != null)
                    {
                        GuideSession.CurrentActiveExecution = execution;
                        Navigator.Navigate(new View.ActiveTourView(execution));
                    }
                    else
                    {
                        Navigator.Navigate(new View.TodayToursView());
                    }
                    break;

                case 2:
                    Tab2Brush = SelectedTabBrush();
                    Navigator.Navigate(new View.FinishedToursView());
                    break;
            }
        }

        private TourExecutionDTO GetCurrentActiveExecution()
        {
            var execution = _executionRepository.GetAll()
                .FirstOrDefault(ex => ex.IsActive &&
                    _tourRepository.GetById(ex.Tour.Id).GuideId == GuideSession.LoggedInUser.Id);

            return execution != null ? new TourExecutionDTO(execution) : null;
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
