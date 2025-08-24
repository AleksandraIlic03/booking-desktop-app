using BookingApp.Model;
using BookingApp.Model.TouristModel;
using BookingApp.Repository.TouristRepository;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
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

namespace BookingApp.View.TouristView
{
    /// <summary>
    /// Interaction logic for SpecialRequestForm.xaml
    /// </summary>
    public partial class SpecialRequestForm : Window, INotifyPropertyChanged
    {
        public User LoggedInUser { get; set; }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string n = "") =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(n));

        public ObservableCollection<TouristInfo> Tourists { get; set; } = new();
        public TouristInfo SelectedTourist { get; set; }

        private SpecialTourRequestRepository _repository = new SpecialTourRequestRepository();

        private string _city;
        public string City
        {
            get { return _city; }
            set {
                if (value != _city)
                {
                    _city = value;
                    OnPropertyChanged("City");
                }
            }
        }

        private string _country;
        public string Country
        {
            get { return _country; }
            set {
                if (value != _country)
                {
                    _country = value;
                    OnPropertyChanged("Country");
                }
            }
        }
        public ObservableCollection<CultureInfo> Languages { get; }

        private CultureInfo _language;
        public CultureInfo SelectedLanguage
        {
            get { return _language; }
            set {
                if (value != _language)
                {
                    _language = value;
                    OnPropertyChanged("Language");
                }
            }
        }

        private string _description;
        public string Description
        {
            get { return _description; }
            set {
                if (value != _description)
                {
                    _description = value;
                    OnPropertyChanged("Description");
                }
            }
        }

        public DateTime EarliestDate { get; set; } = DateTime.Now;
        public DateTime LatestDate { get; set; } = DateTime.Now;

        private string _firstName;

        public string FirstName
        {
            get { return _firstName; }
            set {
                if (value != _firstName)
                {
                    _firstName = value;
                    OnPropertyChanged("FirstName");
                }
            }
        }

        private string _lastName;

        public string LastName
        {
            get { return _lastName; }
            set {
                if (value != _lastName)
                {
                    _lastName = value;
                    OnPropertyChanged("LastName");
                }
            }
        }

        private string _phoneNumber;

        public string PhoneNumber
        {
            get { return _phoneNumber; }
            set {
                if (value != _phoneNumber)
                {
                    _phoneNumber = value;
                    OnPropertyChanged("PhoneNumber");
                }
            }
        }

        private string _age;

        public string Age
        {
            get { return _age; }
            set {
                if (value != _age)
                {
                    _age = value;
                    OnPropertyChanged("Age");
                }
            }
        }

        public SpecialRequestForm(User user)
        {
            InitializeComponent();
            Title = "Special Tour Request Form";
            LoggedInUser = user;
            DataContext = this;
            Languages = new ObservableCollection<CultureInfo>(
                CultureInfo.GetCultures(CultureTypes.SpecificCultures));
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            SpecialRequestsWindow specialRequestsWindow = new SpecialRequestsWindow(LoggedInUser);
            specialRequestsWindow.Show();
            Close();
        }

        private void Home_Click(object sender, RoutedEventArgs e)
        {
            TouristHome touristHome = new TouristHome(LoggedInUser);
            touristHome.Show();
            Close();
        }

        private void Notifications_Click(object sender, RoutedEventArgs e)
        {
            TouristNotificationWindow notificationWindow = new TouristNotificationWindow();
            notificationWindow.Show();
        }

        private void AddTourist_Click(object sender, RoutedEventArgs e)
        {
            AddTourist();
        }

        private void RemoveTourist_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedTourist is TouristInfo selectedTourist)
            {
                Tourists.Remove(selectedTourist);
            }
            else
            {
                MessageBox.Show("Please select a tourist to remove.", "No Selection", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void Submit_Click(object sender, RoutedEventArgs e)
        {
            ReserveTour();
        }

        public void AddTourist()
        {
            if (string.IsNullOrWhiteSpace(FirstName) || string.IsNullOrWhiteSpace(LastName) ||
                string.IsNullOrWhiteSpace(PhoneNumber) || string.IsNullOrWhiteSpace(Age))
            {
                MessageBox.Show("Please fill in all fields.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!long.TryParse(PhoneNumber, out _) || !int.TryParse(Age.ToString(), out _))
            {
                MessageBox.Show("Phone number and age must be numeric.", "Invalid Input", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            var tourist = new TouristInfo(FirstName, LastName, PhoneNumber, Age);
            Tourists.Add(tourist);
            FirstName = LastName = PhoneNumber = Age = string.Empty;
        }

        public void ReserveTour()
        {
            if (Tourists.Count == 0)
            {
                MessageBox.Show("Please add at least one tourist.");
                return;
            }

            var reservation = new SpecialTourRequest(new Location(City, Country), Description, SelectedLanguage, Tourists.ToList(), EarliestDate, LatestDate);
            _repository.Save(reservation);
            MessageBox.Show("Tour reserved successfully!");
            Close();
        }
    }
}
