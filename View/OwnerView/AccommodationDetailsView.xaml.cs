using BookingApp.DTO;
using BookingApp.Model;
using BookingApp.Repository.OwnerRepository;
using BookingApp.DTO.OwnerDTO;
using System;
using System.Windows;
using System.Windows.Controls;
using BookingApp.Service.OwnerService;
using System.Collections.ObjectModel;
using System.Collections.Generic;
using System.Windows.Media;
using System.Windows.Navigation;

namespace BookingApp.View
{
    public partial class AccommodationDetailsView : UserControl
    {
        private User _user;
        private MobileHostWindow _hostWindow;
        private AccommodationDTO _accommodation;

       
        private AccommodationRepository accommodationRepository = new AccommodationRepository();
        private ImageRepository imageRepository = new ImageRepository();
        private ObservableCollection<AccommodationDTO> _accommodations;   
        private readonly AccommodationUIService _service;
        private readonly Dictionary<string, Action> _navigationMap;
        private NotificationBellService _notificationBellService;

        public AccommodationDetailsView(User user, MobileHostWindow hostWindow, AccommodationDTO accommodation)
        {
            InitializeComponent();

            _user = user;
            _hostWindow = hostWindow;
            _accommodation = accommodation;

          
            _service = new AccommodationUIService(_user, _hostWindow, SidebarMenu);

           
            _navigationMap = new Dictionary<string, Action>
            {
                { "Help",()=>_service.Navigation.NavigateToHelpView() },
                { "Requests",()=>_service.Navigation.NavigateToRequestsView() },
                { "RateGuests",()=>_service.Navigation.NavigateToGuestRatingView() },
                { "RegisterAccommodation",()=>_service.Navigation.NavigateToRegisterAccommodationView() },
                   { "SuggestionsWindow",()=>_service.Navigation.NavigateToSuggestionView()},
                { "OwnerView",()=>_service.Navigation.NavigateToOwnerView() },
                 
                { "AccommodationView",()=>_service.Navigation.NavigateToAccommodationView() },
                { "Logout",()=>{ new SignInForm().Show(); Window.GetWindow(this)?.Close(); } },
                { "Forum",()=>_service.Navigation.NavigateToForumView() },
                { "Exit",()=>Window.GetWindow(this)?.Close() },
                { "Home",()=>_hostWindow.MainContent.Content=new OwnerView(_user,_hostWindow) },
                { "Suggestions",()=>{} },
                { "GeneratePdf",()=>{} }
            };

            _accommodation.InitializeImages();

            DataContext = _accommodation;

            if (_accommodation.CurrentImage != null)
                AccommodationImage.Source = _accommodation.CurrentBitmapImage;

            _notificationBellService = new NotificationBellService(_user.Id);
            _notificationBellService.OnTotalCountChanged += count =>
            {
                Dispatcher.Invoke(() =>
                {
                    NotificationCountText.Text = count.ToString();
                    NotificationBadge.Visibility = count > 0 ? Visibility.Visible : Visibility.Collapsed;
                });
            };
            _notificationBellService.Refresh();
        }

        private void MenuButton_Click(object sender, RoutedEventArgs e) => _service.Sidebar.Show();
        private void CloseSidebar_Click(object sender, RoutedEventArgs e) => _service.Sidebar.Hide();

        private void PreviousImageButton_Click(object sender, RoutedEventArgs e)
        {
            _accommodation.ShowPreviousImage();
            AccommodationImage.Source = _accommodation.CurrentBitmapImage;
        }

        private void NextImageButton_Click(object sender, RoutedEventArgs e)
        {
            _accommodation.ShowNextImage();
            AccommodationImage.Source = _accommodation.CurrentBitmapImage;
        }

        private void NotificationButton_Click(object sender, RoutedEventArgs e)
        {
            (_hostWindow as MobileHostWindow)?.NavigateTo(new NotificationsView(_user, _hostWindow));
        }

        private void NavigateButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is string dest && _navigationMap.ContainsKey(dest))
            {
                _navigationMap[dest].Invoke();
            }
        }

        private void DeleteAccommodation_Click(object sender, RoutedEventArgs e)
        {
            if (_accommodation == null) return;

            var result = MessageBox.Show(
                $"Da li ste sigurni da želite da obrišete smeštaj '{_accommodation.Name}'?",
                "Potvrda brisanja",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result != MessageBoxResult.Yes) return;

            try
            {
                accommodationRepository.DeleteById(_accommodation.Id);

                if (_accommodation.Images != null)
                {
                    foreach (var img in _accommodation.Images)
                    {
                        if (System.IO.File.Exists(img.Path))
                            System.IO.File.Delete(img.Path);
                    }
                }

                MessageBox.Show("Smeštaj je uspešno obrisan.",
                    "Obrisano",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);

                _hostWindow.MainContent.Content = new AccommodationView(_user, _hostWindow);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška prilikom brisanja: {ex.Message}",
                    "Greška",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }
        private void Statistika_Click(object sender, RoutedEventArgs e)
        {
            _hostWindow.MainContent.Content = new AccommodationStatisticsView(_user, _hostWindow, _accommodation.Id);
        }
    }
}
