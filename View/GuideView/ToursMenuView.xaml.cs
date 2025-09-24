using BookingApp.DTO.GuideDTO;
using BookingApp.Repository.GuideRepository;
using BookingApp.Service.GuideService;
using System;
using System.Collections.Generic;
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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace BookingApp.View
{
    public partial class ToursMenuView : Page
    {
        private readonly TourExecutionRepository _executionRepository;
        private readonly TourRepository _tourRepository;
        public ToursMenuView()
        {
            InitializeComponent();
            _executionRepository = new TourExecutionRepository();
            _tourRepository = new TourRepository();
            ChangeTab(0);
        }

        private void HandleTabButtonClick(object sender, RoutedEventArgs e)
        {
            if (sender is Button { Tag: string tag } && int.TryParse(tag, out int tabIndex))
            {
                ChangeTab(tabIndex);
            }
        }

        public void ChangeTab(int tabNum)
        {
            var tabActions = new Action[]
            {
                LoadScheduledToursTab,
                LoadTodayToursTab,
                LoadFinishedToursTab
            };

            if (tabNum >= 0 && tabNum < tabActions.Length)
            {
                tabActions[tabNum]();
            }
        }

        private void LoadScheduledToursTab()
        {
            Navigator.Navigate(new ScheduledToursView());
            ResetActiveButtons();
            B0.Fill = SelectedTabBrush();
        }

        private void LoadTodayToursTab()
        {
            ResetActiveButtons();
            B1.Fill = SelectedTabBrush();

            var execution = GetCurrentActiveExecution();

            if (execution != null)
            {
                GuideSession.CurrentActiveExecution = execution;
                Navigator.Navigate(new ActiveTourView(execution));
            }
            else
            {
                Navigator.Navigate(new TodayToursView());
            }
        }

        private void LoadFinishedToursTab()
        {
            Navigator.Navigate(new FinishedToursView());
            ResetActiveButtons();
            B2.Fill = SelectedTabBrush();
        }
        private SolidColorBrush SelectedTabBrush()
        {
            return new SolidColorBrush(Color.FromRgb(0, 131, 138));
        }

        private TourExecutionDTO GetCurrentActiveExecution()
        {
            var execution = _executionRepository.GetAll().FirstOrDefault(ex => ex.IsActive && _tourRepository.GetById(ex.Tour.Id).GuideId == GuideSession.LoggedInUser.Id);
            if (execution != null)
                return new TourExecutionDTO(execution);

            return null;
        }

        private void ResetActiveButtons()
        {
            var buttons = new[] { B0, B1, B2 };
            foreach (var button in buttons)
            {
                button.Fill = new SolidColorBrush(Colors.Transparent);
            }
        }
    }
}
