using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace BookingApp.Service.GuideService
{
    public static class Navigator
    {
        private static Frame _mainFrame;

        public static Page CurrentPage => _mainFrame?.Content as Page;

        public static void Initialize(Frame frame)
        {
            _mainFrame = frame;
        }

        public static void Navigate(Page page)
        {
            _mainFrame?.Navigate(page);
        }

        public static void GoBack()
        {
            if (_mainFrame?.CanGoBack == true)
                _mainFrame.GoBack();
        }
    }
}
