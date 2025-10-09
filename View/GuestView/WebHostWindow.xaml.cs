using BookingApp.Model;
using BookingApp.View;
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
using System.Windows.Shapes;

namespace BookingApp.View
{
    public partial class WebHostWindow : Window
    {
        private UserDTO _guest;
        private readonly Stack<UserControl> _backHistory = new Stack<UserControl>();
        private readonly Stack<UserControl> _forwardHistory = new Stack<UserControl>();

        public WebHostWindow(User user)
        {
            InitializeComponent();

            _guest = UserDTO.FromDTO(user);

            var initialView = new GuestView(_guest, this);
            NavigateTo(initialView, false);
        }

        public void NavigateTo(UserControl nextPage, bool storeHistory = true)
        {
            if (MainContent.Content != null && storeHistory)
            {
                _backHistory.Push((UserControl)MainContent.Content);
                _forwardHistory.Clear();
            }
            MainContent.Content = nextPage;
        }

        public void GoBack()
        {
            if (_backHistory.Count > 0)
            {
                var currentView = (UserControl)MainContent.Content;
                _forwardHistory.Push(currentView);

                var previousView = _backHistory.Pop();
                MainContent.Content = previousView;
            }
        }

        public void GoForward()
        {
            if (_forwardHistory.Count > 0)
            {
                var currentView = (UserControl)MainContent.Content;
                _backHistory.Push(currentView);

                var nextView = _forwardHistory.Pop();
                MainContent.Content = nextView;
            }
        }

    }
}
