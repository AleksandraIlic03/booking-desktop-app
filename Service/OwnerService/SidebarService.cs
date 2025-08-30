using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows;

namespace BookingApp.Service.OwnerService
{
    internal class SidebarService
    {
        private readonly FrameworkElement _sidebar; // bilo koji UI element

        public SidebarService(FrameworkElement sidebar)
        {
            _sidebar = sidebar;
        }

        public void Show()
        {
            _sidebar.Visibility = Visibility.Visible;

            var animation = new System.Windows.Media.Animation.DoubleAnimation
            {
                From = -280,
                To = 0,
                Duration = TimeSpan.FromMilliseconds(300),
                AccelerationRatio = 0.3
            };

            var transform = _sidebar.RenderTransform as TranslateTransform;
            transform?.BeginAnimation(System.Windows.Media.TranslateTransform.XProperty, animation);
        }

        public void Hide()
        {
            _sidebar.Visibility = Visibility.Collapsed;
        }
    }
}
