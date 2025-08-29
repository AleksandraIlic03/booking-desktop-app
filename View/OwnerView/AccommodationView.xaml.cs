using BookingApp.Model;
using BookingApp.Model.OwnerModel;
using BookingApp.Repository.OwnerRepository;
using BookingApp.Service.OwnerService;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
        private ObservableCollection<Accommodation> _accommodations;
        private readonly AccommodationUIService _service;
        private readonly Dictionary<string, Action> _navigationMap;

        public AccommodationView(User user, MobileHostWindow hostWindow)
        {
            InitializeComponent();
            _user = user; _hostWindow = hostWindow;
            _service = new AccommodationUIService(_user, _hostWindow, SidebarMenu);
            _navigationMap = new Dictionary<string, Action>{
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
                { "GeneratePdf",()=>{} } };
            LoadAccommodations();
            _service.Images.StartImageRotation(_accommodations);
        }

        private void LoadAccommodations()
        {
            var accommodations = accommodationRepository.GetByOwnerId(_user.Id);
            foreach (var a in accommodations) { a.Images = imageRepository.GetByAccommodationId(a.Id); a.CurrentImageIndex = 0; }
            _accommodations = new ObservableCollection<Accommodation>(accommodations);
            AccommodationListPanel.ItemsSource = _accommodations;
        }

        private void DeleteAccommodation_Click(object sender, RoutedEventArgs e)
        {
            var a = (sender as Button)?.DataContext as Accommodation;
            if (a != null) { accommodationRepository.Delete(a); LoadAccommodations(); }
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

        private void PreviousImage_Click(object sender, RoutedEventArgs e) => _service.Images.ShowPreviousImage((sender as Button)?.Tag as Accommodation);
        private void NextImage_Click(object sender, RoutedEventArgs e) => _service.Images.ShowNextImage((sender as Button)?.Tag as Accommodation);
        private void HomeButton_Click(object sender, RoutedEventArgs e) => _hostWindow.MainContent.Content = new OwnerView(_user, _hostWindow);
        private void MenuButton_Click(object sender, RoutedEventArgs e) => _service.Sidebar.Show();
        private void CloseSidebar_Click(object sender, RoutedEventArgs e) => _service.Sidebar.Hide();
        private void AddButton_Click(object sender, RoutedEventArgs e) => _service.Navigation.NavigateToRegisterAccommodationView();

        private void NavigateButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is string dest && _navigationMap.ContainsKey(dest))
            { _service.Images?.StopImageRotation(); _navigationMap[dest].Invoke(); }
        }
    }
}
