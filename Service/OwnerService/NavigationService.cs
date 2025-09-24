using BookingApp.Model;
using BookingApp.View;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.Service.OwnerService
{
    internal class NavigationService
    {

        private readonly MobileHostWindow _hostWindow;
        private readonly User _user;
        private readonly AccommodationDTO _accommodationDTO;

        public NavigationService(User user, MobileHostWindow hostWindow)
        {
            _user = user;
            _hostWindow = hostWindow;
        }

        public void NavigateToOwnerView() =>
            _hostWindow.MainContent.Content = new OwnerView(_user, _hostWindow);

        public void NavigateToSuggestionView() =>
           _hostWindow.MainContent.Content = new SuggestionsWindow(_user, _hostWindow);

        public void NavigateAccDetails() =>
           _hostWindow.MainContent.Content = new AccommodationDetailsView(_user, _hostWindow, _accommodationDTO);
        public void NavigateToForumView() =>
           _hostWindow.MainContent.Content = new ForumView(_user, _hostWindow);

        public void NavigateToAccommodationView() =>
            _hostWindow.MainContent.Content = new AccommodationView(_user, _hostWindow);

        public void NavigateToRegisterAccommodationView() =>
            _hostWindow.NavigateTo(new RegisterAccommodationView(_user, _hostWindow, typeof(AccommodationView)));

        public void NavigateToHelpView() =>
            _hostWindow.NavigateTo(new HelpView(_user, _hostWindow));

        public void NavigateToGuestRatingView() =>
            _hostWindow.NavigateTo(new GuestRatingView(_user, _hostWindow));

        public void NavigateToRequestsView() =>
            _hostWindow.NavigateTo(new RescheduleRequestsView(_user, _hostWindow));

    }
}
