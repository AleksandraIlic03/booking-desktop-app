using BookingApp.Model;
using BookingApp.View;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace BookingApp.Service.OwnerService
{
    internal class AccommodationUIService
    {
        public AccommodationSearchService Search { get; }
        public AccommodationImageService Images { get; }
        public AccommodationNavigationService Navigation { get; }
        public SidebarService Sidebar { get; }

        public AccommodationUIService(User user, MobileHostWindow hostWindow, FrameworkElement sidebarMenu)
        {
            Search = new AccommodationSearchService();
            Images = new AccommodationImageService();
            Navigation = new AccommodationNavigationService(user, hostWindow);

            // Ovde tip može biti FrameworkElement da Border radi
            Sidebar = new SidebarService(sidebarMenu);
        }
    }
}
