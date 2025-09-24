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
using System.Windows.Input;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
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
            var vm = _registerVm;
            if (vm == null) return;
            var selectedType = (TypeCombo.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "Apartman";
            int maxGuests = MaxGuestsBox.Value ?? 0;
            int minDays = MinDaysBox.Value ?? 0;
            int cancelDeadline = CancelDeadlineBox.Value.HasValue ? CancelDeadlineBox.Value.Value : 1;
            var dto = new AccommodationDTO
            {
                Name = NameBox.Text?.Trim(),
                City = CityBox.Text?.Trim(),
                Country = CountryBox.Text?.Trim(),
                MaxGuests = maxGuests,
                MinDays = minDays,
                CancelDeadline = cancelDeadline,
                Type = new BookingApp.DTO.OwnerDTO.AccommodationTypeDTO { Name = selectedType }
            };

            if (!vm.Submit(dto, out string error))
            {
                MessageBox.Show(error, "Greška", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            _hostWindow.MainContent.Content = new AccommodationView(_user, _hostWindow);
            MessageBox.Show("Uspešno ste registrovali smeštaj!", "Uspeh", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        private void NotificationButton_Click(object sender, RoutedEventArgs e)
        {

            (_hostWindow as MobileHostWindow)?.NavigateTo(new NotificationsView(_user, _hostWindow));
        }


        private void ValidateTextBox(TextBox box, TextBlock errorText)
        {
            if (!Regex.IsMatch(box.Text, @"^[a-zA-Z\s]*$") || string.IsNullOrWhiteSpace(box.Text))
            {
                errorText.Text = "Polje može sadržati samo slova!";
                errorText.Visibility = Visibility.Visible;
                box.BorderBrush = Brushes.Red;
            }
            else
            {
                errorText.Visibility = Visibility.Collapsed;
                box.ClearValue(Border.BorderBrushProperty); 
            }
        }

        private void NameBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            ValidateTextBox(NameBox, NameErrorText);
        }

        private void CityBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            ValidateTextBox(CityBox, CityErrorText);
        }

        private void CountryBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            ValidateTextBox(CountryBox, CountryErrorText);
        }

    }
}
