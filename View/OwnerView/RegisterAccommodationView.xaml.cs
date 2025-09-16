using BookingApp.Model;
using BookingApp.Model.OwnerModel;
using BookingApp.Repository;
using BookingApp.Repository.OwnerRepository;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using ModelImage = BookingApp.Model.OwnerModel.Image;
using BookingApp.ViewModels.OwnerViewModels;
using BookingApp.Service.OwnerService;
using BookingApp.DTO.OwnerDTO;

namespace BookingApp.View
{
    public partial class RegisterAccommodationView : UserControl
    {
        private MobileHostWindow _hostWindow;
        private User _user;
        private Type _previousView;
        private SidebarService _sidebarService;
        private NavigationService _navigationService;
        private readonly Dictionary<string, Action> _navigationMap;
        private NotificationBellService _notificationServiceBell;
        public RegisterAccommodationView(User user, MobileHostWindow hostWindow, Type previousView)
        {
            InitializeComponent();
            _user = user;
            _hostWindow = hostWindow;
            _previousView = previousView;
            DataContext = new RegisterAccommodationViewModel(_user);
            _sidebarService = new SidebarService(SidebarMenu);
            _navigationService = new NavigationService(_user, _hostWindow);
            _navigationMap = new Dictionary<string, Action>
            {
                {"Back", () => {
                    if (_previousView == typeof(AccommodationView))
                        _navigationService.NavigateToAccommodationView();
                    else
                        _navigationService.NavigateToOwnerView();
                }},
                {"Home", () => _navigationService.NavigateToOwnerView()},
                {"Accommodation", () => _navigationService.NavigateToAccommodationView()},
                {"Add", () => _navigationService.NavigateToRegisterAccommodationView()},
                {"Help", () => _navigationService.NavigateToHelpView()},
                {"Requests", () => _navigationService.NavigateToRequestsView()},
                {"RateGuests", () => _navigationService.NavigateToGuestRatingView()},
                {"Exit", () => Window.GetWindow(this)?.Close()},
                {"Logout", () => { new SignInForm().Show(); Window.GetWindow(this)?.Close(); }},
                {"Menu", () => _sidebarService.Show()},
                {"CloseSidebar", () => _sidebarService.Hide()},
            };

            _notificationServiceBell = new NotificationBellService(_user.Id);
            _notificationServiceBell.OnTotalCountChanged += count =>
            {
                Dispatcher.Invoke(() =>
                {
                    NotificationCountText.Text = count.ToString();
                    NotificationBadge.Visibility = count > 0 ? Visibility.Visible : Visibility.Collapsed;
                });
            };
            _notificationServiceBell.Refresh();

        }
        private void CloseSidebar_Click(object sender, RoutedEventArgs e) => _sidebarService.Hide();
        private void NavigationButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is string key && _navigationMap.ContainsKey(key))
            {
                _navigationMap[key].Invoke();
            }
        }
        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            if (_previousView == typeof(AccommodationView))
            {
                _navigationService.NavigateToAccommodationView();
            }
            else if (_previousView == typeof(OwnerView))
            {
                _navigationService.NavigateToOwnerView();
            }
        }
       private void TextBox_GotFocus(object sender, RoutedEventArgs e)
        {
            if (sender is TextBox box && box.Foreground == Brushes.Gray)
            {
                box.Text = "";
                box.Foreground = Brushes.Black;
            }
        }
        private void TextBox_LostFocus(object sender, RoutedEventArgs e)
        {
            SetPlaceholderIfEmpty(NameBox, "Naziv smeštaja");
            SetPlaceholderIfEmpty(CityBox, "Grad");
            SetPlaceholderIfEmpty(CountryBox, "Država");
            SetPlaceholderIfEmpty(MaxGuestsBox, "Max broj gostiju");
            SetPlaceholderIfEmpty(MinDaysBox, "Min broj dana za rezervaciju");
            SetPlaceholderIfEmpty(CancelDeadlineBox, "Broj dana do otkazivanja (default 1)");
            SetPlaceholderIfEmpty(ImagesBox, "Putanje do slika, odvojene zarezom");
        }
        private void SetPlaceholderIfEmpty(TextBox box, string placeholder)
        {
            if (string.IsNullOrWhiteSpace(box.Text))
            {
                box.Text = placeholder;
                box.Foreground = Brushes.Gray;
            }
        }
        private void SelectImages_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog
            {
                Multiselect = true,
                Filter = "Image files (*.png;*.jpg;*.jpeg)|*.png;*.jpg;*.jpeg"
            };
            if (dlg.ShowDialog() != true) return;
            var vm = DataContext as RegisterAccommodationViewModel;
            if (vm == null) return;
            string[] paths = vm.CopyImagesToProject(dlg.FileNames);
            ImagesBox.Text = string.Join(", ", paths);
            ImagesBox.Foreground = Brushes.Black;
        }
        private void Submit_Click(object sender, RoutedEventArgs e)
        {
            var vm = DataContext as RegisterAccommodationViewModel;
            if (vm == null) return;
            var dto = new AccommodationDTO
            {
                Name = NameBox.Text,
                City = CityBox.Text,
                Country = CountryBox.Text,
                MaxGuests = int.TryParse(MaxGuestsBox.Text, out int mg) ? mg : 0,
                MinDays = int.TryParse(MinDaysBox.Text, out int md) ? md : 0,
                CancelDeadline = int.TryParse(CancelDeadlineBox.Text, out int cd) ? cd : 1,
                Type = new AccommodationTypeDTO
                {
                    Name = ApartmentRadio.IsChecked == true ? "Apartman" :
                           HouseRadio.IsChecked == true ? "Kuća" : "Koliba"
                },
                ImagePaths = ImagesBox.Text.Split(',').Select(p => p.Trim()).ToArray()
            };
            vm.Submit(dto, out _); 
            _hostWindow.MainContent.Content = new AccommodationView(_user, _hostWindow);
        }
        private void NotificationButton_Click(object sender, RoutedEventArgs e)
        {

            (_hostWindow as MobileHostWindow)?.NavigateTo(new NotificationsView(_user, _hostWindow));
        }

        private void UpdateNotificationBadge(int count)
        {
            if (count > 0)
            {
                NotificationBadge.Visibility = Visibility.Visible;
                NotificationCountText.Text = count.ToString();
            }
            else
            {
                NotificationBadge.Visibility = Visibility.Collapsed;
            }
        }
    }
}
