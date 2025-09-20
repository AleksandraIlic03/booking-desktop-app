using BookingApp.View;
using System;
using System.Windows;
using System.Windows.Controls;

namespace BookingApp.Service.GuestService.Helper
{
    public class NavigationHelper 
    {
        
        public static void Navigate(FrameworkElement sender, Func<WebHostWindow, UserControl> createView)
        {
            if (Window.GetWindow(sender) is WebHostWindow hostWindow)
                hostWindow.NavigateTo(createView(hostWindow));
        }

        

    }

}
