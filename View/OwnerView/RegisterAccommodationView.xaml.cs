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
using BookingApp.ViewModels.OwnerViewModels;
using BookingApp.Service.OwnerService;
using BookingApp.DTO.OwnerDTO;
using System.Windows.Input;
using System.Text.RegularExpressions;
using ModelImage = BookingApp.Model.OwnerModel.Image;
using BookingApp.Service.OwnerService.OwnerHelper;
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
        private readonly ReportsViewModel _reportsViewModel;
        private readonly RegisterAccommodationViewModel _registerVm;
        private readonly AccommodationRegistrationService _registrationService;
        public RegisterAccommodationView(User user, MobileHostWindow hostWindow, Type previousView)
        {
            InitializeComponent();
            _user = user;
            _hostWindow = hostWindow;
            _reportsViewModel = new ReportsViewModel(_user);
            DataContext = _reportsViewModel;
            _previousView = previousView;
            _registerVm = new RegisterAccommodationViewModel(_user);
            DataContext = _registerVm;
            _registrationService = new AccommodationRegistrationService(_registerVm, _user, _hostWindow);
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
                   {"Forum", ()=>_hostWindow.NavigateTo(new ForumView(_user, _hostWindow))},
                { "SuggestionsWindow",()=>_navigationService.NavigateToSuggestionView()},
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
        private void SelectImages_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new Microsoft.Win32.OpenFileDialog
            {
                Multiselect = true,
                Filter = "Image files (*.png;*.jpg;*.jpeg)|*.png;*.jpg;*.jpeg"
            };
            if (dlg.ShowDialog() != true) return;
            _registerVm.AddImages(dlg.FileNames);
        }
        private void Submit_Click(object sender, RoutedEventArgs e)
        {
            int maxGuests = MaxGuestsBox.Value ?? 0;
            int minDays = MinDaysBox.Value ?? 0;
            int cancelDeadline = CancelDeadlineBox.Value ?? 1;
            string selectedType = (TypeCombo.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "Apartman";
            _registrationService.SubmitAccommodation(
                NameBox.Text?.Trim(),
                CityBox.Text?.Trim(),
                CountryBox.Text?.Trim(),
                maxGuests,
                minDays,
                cancelDeadline,
                selectedType
            );
        }
        private void NotificationButton_Click(object sender, RoutedEventArgs e) => (_hostWindow as MobileHostWindow)?.NavigateTo(new NotificationsView(_user, _hostWindow));
    
        private void NameBox_TextChanged(object sender, TextChangedEventArgs e) => TextBoxValidator.Validate(NameBox, NameErrorText);
        private void CityBox_TextChanged(object sender, TextChangedEventArgs e) => TextBoxValidator.Validate(CityBox, CityErrorText);
        private void CountryBox_TextChanged(object sender, TextChangedEventArgs e) => TextBoxValidator.Validate(CountryBox, CountryErrorText);
    }
}
