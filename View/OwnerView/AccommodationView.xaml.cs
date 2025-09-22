using BookingApp.DTO;
using BookingApp.DTO.OwnerDTO;
using BookingApp.Model;
using BookingApp.Model.OwnerModel;
using BookingApp.Repository.OwnerRepository;
using BookingApp.Service.OwnerService;
using BookingApp.ViewModels.OwnerViewModels;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace BookingApp.View
{
    public partial class AccommodationView : UserControl
    {
        private User _user;
        private MobileHostWindow _hostWindow;
        private AccommodationRepository accommodationRepository = new AccommodationRepository();
        private ImageRepository imageRepository = new ImageRepository();
        private ObservableCollection<AccommodationDTO> _accommodations;
        private readonly AccommodationUIService _service;
        private readonly System.Collections.Generic.Dictionary<string, Action> _navigationMap;
        private NotificationBellService _notificationBellService;
        private readonly ReportsViewModel _reportsViewModel;
        public AccommodationView(User user, MobileHostWindow hostWindow)
        {
            InitializeComponent();
            _user = user; _hostWindow = hostWindow;
            _reportsViewModel = new ReportsViewModel(_user);
            DataContext = _reportsViewModel;
           
            _service = new AccommodationUIService(_user, _hostWindow, SidebarMenu);
            _navigationMap = new System.Collections.Generic.Dictionary<string, Action>
            {
                { "Help",()=>_service.Navigation.NavigateToHelpView()},
                { "Requests",()=>_service.Navigation.NavigateToRequestsView()},
                { "RateGuests",()=>_service.Navigation.NavigateToGuestRatingView()},
                { "RegisterAccommodation",()=>_service.Navigation.NavigateToRegisterAccommodationView()},
                { "OwnerView",()=>_service.Navigation.NavigateToOwnerView()},
                { "AccommodationView",()=>_service.Navigation.NavigateToAccommodationView()},
                { "Logout",()=>{ new SignInForm().Show(); Window.GetWindow(this)?.Close(); } },
                { "Exit",()=>Window.GetWindow(this)?.Close()},
                { "Home",()=>_hostWindow.MainContent.Content=new OwnerView(_user,_hostWindow)},
                { "Suggestions",()=>{} },
                { "GeneratePdf",()=>{} }
            };
            LoadAccommodations();
            _service.Images.StartImageRotation(_accommodations);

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
        private void LoadAccommodations()
        {
            var accommodations = accommodationRepository.GetByOwnerId(_user.Id);
            var dtoList = accommodations.Select(a => ToAccommodationDTO(a)).ToList();
            _accommodations = new ObservableCollection<AccommodationDTO>(dtoList);
            AccommodationListPanel.ItemsSource = _accommodations;
            AccommodationListPanel.UpdateLayout();

            _service.Images.StartImageRotation(_accommodations);
        }
        private AccommodationDTO ToAccommodationDTO(Accommodation a)
        {
            var images = imageRepository
                .GetByAccommodationId(a.Id)
                .Select(img => new ImageDTO { Id = img.Id, Path = img.Path })
                .ToList();
            var dto = new AccommodationDTO
            {
                Id = a.Id,
                Name = a.Name,
                Location = LocationDTO.FromModel(a.Location),
                Type = AccommodationTypeDTO.FromModel(a.Type),
                MaxGuests = a.MaxGuests,
                MinDays = a.MinReservationDays,
                CancelDeadline = a.CancellationDeadLineDays,
                Images = images
            };
            dto.InitializeImages();
            return dto;
        }
        private void DeleteAccommodation_Click(object sender, RoutedEventArgs e)
        {
            var a = (sender as Button)?.DataContext as AccommodationDTO;
            if (a != null)
            {
                accommodationRepository.DeleteById(a.Id); 
                LoadAccommodations();
            }
        }
        private void SearchBox_GotFocus(object sender, RoutedEventArgs e)
        {
            var b = sender as TextBox;
            if (b != null && b.Text == "Pretraži...") { b.Text = ""; b.Foreground = new SolidColorBrush(Colors.Black); }
        }
        private void SearchBox_LostFocus(object sender, RoutedEventArgs e)
        {
            var b = sender as TextBox;
            if (b != null && string.IsNullOrWhiteSpace(b.Text)) { b.Text = "Pretraži..."; b.Foreground = new SolidColorBrush(Colors.Gray); }
        }
        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (_accommodations == null) return;
            AccommodationListPanel.ItemsSource = _service.Search.FilterAccommodations(_accommodations, SearchBox.Text);
        }
        private void PreviousImage_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as Button)?.Tag is AccommodationDTO dto)
                dto.ShowPreviousImage();
        }

        private void NextImage_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as Button)?.Tag is AccommodationDTO dto)
                dto.ShowNextImage();
        }
        private void MenuButton_Click(object sender, RoutedEventArgs e) => _service.Sidebar.Show();
        private void CloseSidebar_Click(object sender, RoutedEventArgs e) => _service.Sidebar.Hide();
        private void NavigateButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is string dest && _navigationMap.ContainsKey(dest))
            {
                _service.Images?.StopImageRotation();
                _navigationMap[dest].Invoke();
            }
        }
        private void NotificationButton_Click(object sender, RoutedEventArgs e)
        {

            (_hostWindow as MobileHostWindow)?.NavigateTo(new NotificationsView(_user, _hostWindow));
        }
        private void DetailsButton_Click(object sender, RoutedEventArgs e)
        {
            // Dobavi DTO smeštaja koji je kliknut
            var accommodation = (sender as Button)?.DataContext as AccommodationDTO;
            if (accommodation == null) return;

            // Navigiraj na detalje prosleđujući DTO
            (_hostWindow as MobileHostWindow)?.NavigateTo(
                new AccommodationDetailsView(_user, _hostWindow, accommodation)
            );
        }


    }
}
