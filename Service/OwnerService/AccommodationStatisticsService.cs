using BookingApp.Model;
using BookingApp.Service.OwnerService.OwnerHelper;
using BookingApp.View;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace BookingApp.Service.OwnerService
{
    public class AccommodationStatisticsService
    {
        private readonly AccommodationStatUIService _accommodationService;
        private readonly AccommodationUIService _uiService;

        public AccommodationStatisticsService(User user, MobileHostWindow hostWindow, StackPanel sidebarMenu)
        {
            _accommodationService = new AccommodationStatUIService();
            _uiService = new AccommodationUIService(user, hostWindow, sidebarMenu);
        }

        public ObservableCollection<AccommodationDTO> LoadAccommodations(int userId)
        {
            var accommodations = _accommodationService.LoadAccommodations(userId);
            _uiService.Images.StartImageRotation(accommodations);
            return accommodations;
        }

        public void HandleNavigation(string destination, User user, MobileHostWindow hostWindow)
        {
            _uiService.Images?.StopImageRotation();

            switch (destination)
            {
                case "Help":
                    _uiService.Navigation.NavigateToHelpView();
                    break;
                case "Requests":
                    _uiService.Navigation.NavigateToRequestsView();
                    break;
                case "RateGuests":
                    _uiService.Navigation.NavigateToGuestRatingView();
                    break;
                case "RegisterAccommodation":
                    _uiService.Navigation.NavigateToRegisterAccommodationView();
                    break;
                case "OwnerView":
                    _uiService.Navigation.NavigateToOwnerView();
                    break;
                case "Forum":
                    _uiService.Navigation.NavigateToForumView();
                    break;
                case "Details":
                    _uiService.Navigation.NavigateAccDetails();
                    break;
                case "Logout":
                    new SignInForm().Show();
                    System.Windows.Window.GetWindow(hostWindow)?.Close();
                    break;
                case "Exit":
                    System.Windows.Window.GetWindow(hostWindow)?.Close();
                    break;
                case "Home":
                    hostWindow.MainContent.Content = new OwnerView(user, hostWindow);
                    break;
            }
        }

        public void ShowSidebar() => _uiService.Sidebar.Show();
        public void HideSidebar() => _uiService.Sidebar.Hide();
    }
}
