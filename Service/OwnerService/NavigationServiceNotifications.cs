using BookingApp.View;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookingApp.Model; 
using BookingApp.View;  
using System.Collections.Generic;
using System.Windows.Controls; 

namespace BookingApp.Service.OwnerService
{
    public class NavigationServiceNotifications
    {
        private readonly MobileHostWindow _hostWindow;
        private readonly Stack<UserControl> _navigationStack = new();

        public NavigationServiceNotifications(MobileHostWindow hostWindow)
        {
            _hostWindow = hostWindow;
        }

        public void NavigateTo(UserControl newView)
        {
            if (_hostWindow.MainContent.Content is UserControl currentView)
                _navigationStack.Push(currentView); // dodajemo trenutni view u stack

            _hostWindow.MainContent.Content = newView;
        }

        public void GoBack()
        {
            if (_navigationStack.Count > 0)
                _hostWindow.MainContent.Content = _navigationStack.Pop();
        }

        public bool CanGoBack() => _navigationStack.Count > 0;
    }
}
