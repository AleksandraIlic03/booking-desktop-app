using BookingApp.Model;
using BookingApp.Repository;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace BookingApp.View
{
    /// <summary>
    /// Interaction logic for GuestRatingView.xaml
    /// </summary>
    public partial class GuestRatingView : UserControl
    {
        private User _user;
        private MobileHostWindow _hostWindow;
        private GuestStayRepository _guestStayRepo;
        private GuestRatingRepository _guestRatingRepo;

        private ObservableCollection<GuestStay> _pendingGuestStays;
        private GuestStay _selectedGuestStay;
        private UserRepository _userRepo = new UserRepository();

        public GuestRatingView(User user, MobileHostWindow hostWindow)
        {
            InitializeComponent();
            _user = user;
            _hostWindow = hostWindow;


            _guestStayRepo = new GuestStayRepository();
            _guestRatingRepo = new GuestRatingRepository();


            LoadPendingGuestStays();
        }

        private void LoadPendingGuestStays()
        {
            var pendingStays = _guestStayRepo.GetPendingReviewsByOwner(_user.Id);

            var expiredStays = pendingStays.Where(s => s.RemainingDays <= 0).ToList();
            foreach (var expired in expiredStays)
            {
                _guestStayRepo.Delete(expired); 
            }

            pendingStays = _guestStayRepo.GetPendingReviewsByOwner(_user.Id);

            var filteredStays = pendingStays
                .Where(s => s.RemainingDays > 0)
                .OrderBy(s => s.RemainingDays)
                .ToList();

            var accommodationRepo = new AccommodationRepository();

            foreach (var stay in filteredStays)
            {
                var guest = _userRepo.GetById(stay.GuestId);
                stay.GuestName = guest?.Username ?? "Nepoznat gost";

                stay.AccommodationName = accommodationRepo.GetAccommodationNameById(stay.AccommodationId.ToString());
            }

            _pendingGuestStays = new ObservableCollection<GuestStay>(filteredStays);
            GuestsToRateItemsControl.ItemsSource = _pendingGuestStays;
        }


       

        private void SaveRatingButton_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            if (button == null) return;

            var guestStay = button.DataContext as GuestStay;
            if (guestStay == null)
            {
                MessageBox.Show("Greška: nije moguće pronaći podatke o boravku gosta.");
                return;
            }

            var container = GuestsToRateItemsControl.ItemContainerGenerator.ContainerFromItem(guestStay) as FrameworkElement;
            if (container == null)
            {
                MessageBox.Show("Greška: nije moguće pronaći UI element.");
                return;
            }

            var cleanlinessCombo = FindVisualChildByName<ComboBox>(container, "CleanlinessComboBox");
            var rulesRespectCombo = FindVisualChildByName<ComboBox>(container, "RulesRespectComboBox");
            var commentBox = FindVisualChildByName<TextBox>(container, "CommentBox");

            if (cleanlinessCombo == null || rulesRespectCombo == null || commentBox == null)
            {
                MessageBox.Show("Greška: Nisu pronađeni svi elementi za unos ocene.");
                return;
            }

            int cleanliness = cleanlinessCombo.SelectedIndex + 1;
            int rulesRespect = rulesRespectCombo.SelectedIndex + 1;
            string comment = commentBox.Text.Trim();

            if (cleanliness < 1 || cleanliness > 5 || rulesRespect < 1 || rulesRespect > 5)
            {
                MessageBox.Show("Ocene moraju biti između 1 i 5.");
                return;
            }

            var existingRating = _guestRatingRepo.GetAll()
                .FirstOrDefault(r => r.StayId == guestStay.Id && r.RaterID == _user.Id);

            if (existingRating == null)
            {
                var rating = new GuestRating
                {
                    RaterID = _user.Id,
                    GuestID = guestStay.GuestId,
                    AccommodationId = guestStay.AccommodationId,
                    Cleanliness = cleanliness,
                    RuleRespect = rulesRespect,
                    Comment = comment,
                    RatingDate = DateTime.Now,
                    DeadlineDate = guestStay.EndDate.AddDays(5),
                    StayId = guestStay.Id
                };

                var savedRating = _guestRatingRepo.Save(rating);
                if (savedRating.Id == 0)
                {
                    MessageBox.Show("Greška pri čuvanju ocene!");
                    return;
                }
            }
            else
            {
                existingRating.Cleanliness = cleanliness;
                existingRating.RuleRespect = rulesRespect;
                existingRating.Comment = comment;
                existingRating.RatingDate = DateTime.Now;
                existingRating.DeadlineDate = guestStay.EndDate.AddDays(5);

                _guestRatingRepo.Update(existingRating);
            }

            guestStay.IsReviewedByOwner = true;
            _guestStayRepo.Update(guestStay);

            MessageBox.Show("Gost je uspešno ocenjen.");

            LoadPendingGuestStays();
        }

       
        private T FindVisualChildByName<T>(DependencyObject parent, string name) where T : FrameworkElement
        {
            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
            {
                var child = VisualTreeHelper.GetChild(parent, i);
                if (child is T fe && fe.Name == name)
                    return fe;

                var result = FindVisualChildByName<T>(child, name);
                if (result != null)
                    return result;
            }
            return null;
        }




        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            // Primer: navigacija nazad ili neka akcija
            var window = Window.GetWindow(this) as MobileHostWindow;
            if (window != null)
            {
                // Recimo vrati se na OwnerView
                window.NavigateTo(new OwnerView(_user, _hostWindow));
            }
        }

        private void ExitButton_Click(object sender, RoutedEventArgs e)
        {
            Window.GetWindow(this)?.Close();

        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            var window = Window.GetWindow(this) as MobileHostWindow;
            if (window != null)
            {
                window.NavigateTo(new OwnerView(_user, _hostWindow));
            }
        }

        private void AccommodationButton_Click(object sender, RoutedEventArgs e)
        {
            var window = Window.GetWindow(this) as MobileHostWindow;
            if (window != null)
            {
                window.NavigateTo(new AccommodationView(_user, window));
            }
        }

        private void CommentBox_GotFocus(object sender, RoutedEventArgs e)
        {
            TextBox box = sender as TextBox;
            if (box != null && box.Foreground == Brushes.Gray)
            {
                box.Text = "";
                box.Foreground = Brushes.Black;
            }
        }

        private void CommentBox_LostFocus(object sender, RoutedEventArgs e)
        {
            TextBox box = sender as TextBox;
            if (box != null && string.IsNullOrWhiteSpace(box.Text))
            {
                box.Text = "Komentar";
                box.Foreground = Brushes.Gray;
            }
        }
    }
}
