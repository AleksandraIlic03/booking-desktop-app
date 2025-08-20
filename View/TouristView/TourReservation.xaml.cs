using BookingApp.Model;
using BookingApp.Model.GuideModel;
using BookingApp.Model.TouristModel;
using BookingApp.Repository.TouristRepository;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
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


namespace BookingApp.View
{
    /// <summary>
    /// Interaction logic for TourReservation.xaml
    /// </summary>
    public partial class TourReservation : Window, INotifyPropertyChanged
    {
        public static ObservableCollection<Tour> Tour { get; set; } = new();
        //public User CurrentUser { get; set; }
        public Tour SelectedTour { get; set; }

        public TouristInfo SelectedTourist { get; set; }

        //public TouristInfo NewTourist { get; set; }

        public ObservableCollection<TouristInfo> Tourists { get; set; } = new();

        public ObservableCollection<DateTime> AvailableDates { get; set; }

        public TourReservationRepository _repository;

        // private readonly TourRepository _tourRepository;

        public TourReservation(Tour selected)
        {
            InitializeComponent();
            DataContext = this;
            //CurrentUser = current;
            SelectedTour = selected;
            Title = $"Reserve tour: {SelectedTour.Name}";
            Tour = new ObservableCollection<Tour> { SelectedTour };
            _repository = new TourReservationRepository();
            AvailableDates = new ObservableCollection<DateTime>(SelectedTour.StartTimes);
        }

        private string _firstName;
        public string FirstName
        {
            get => _firstName;
            set
            {
                if (value != _firstName)
                {
                    _firstName = value;
                    OnPropertyChanged();
                }
            }
        }
        private string _lastName;
        public string LastName
        {
            get => _lastName;
            set
            {
                if (value != _lastName)
                {
                    _lastName = value;
                    OnPropertyChanged();
                }
            }
        }

        private string _phoneNumber;
        public string PhoneNumber
        {
            get => _phoneNumber;
            set
            {
                if (value != _phoneNumber)
                {
                    _phoneNumber = value;
                    OnPropertyChanged();
                }
            }
        }

        private string _age;
        public string Age
        {
            get => _age;
            set
            {
                if (value != _age)
                {
                    _age = value;
                    OnPropertyChanged();
                }
            }
        }

        private DateTime _selectedDate;
        public DateTime SelectedDate
        {
            get => _selectedDate;
            set
            {
                _selectedDate = value;
                OnPropertyChanged();
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string n = "") =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(n));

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
            if (!CheckIfAvailable())
                return;

            var reservation = new Model.TourReservation(SelectedTour.Id, Tourists.ToList(), SelectedDate, Tourists.Count);
            _repository.Save(reservation);
            MessageBox.Show("Tour reserved successfully!");
            Close();
        }

        private void AddTourist_Click(object sender, RoutedEventArgs e)
        {
            AddTourist();
        }

        private void ReserveTour_Click(object sender, RoutedEventArgs e)
        {
            ReserveTour();
        }

        private void RemoveTourist_Click(object sender, RoutedEventArgs e)
        {
            Tourists.Remove(SelectedTourist);
        }

        private bool CheckIfAvailable()
        {
            if (Tourists.Count > SelectedTour.Capacity)
            {
                MessageBox.Show($"Cannot reserve for more than {SelectedTour.Capacity} tourists.");
                return false;
            }

            var allReservations = _repository.GetAll();
            int touristCount = 0;

            foreach ( var reservation in allReservations )
            {
                if (reservation.TourId == SelectedTour.Id && reservation.ReservationDate.Date == SelectedDate.Date)
                {
                    touristCount += reservation.TouristCount;
                }
            }

            if(touristCount == SelectedTour.Capacity)
            {
                Close();
                MessageBox.Show("The selected date is fully booked. Here are other tours in the area.");
                var parentWindow = this.Owner as TourSearch;
                parentWindow?.SearchAltTours(SelectedTour.Location.Country, SelectedTour);

                return false;
            }

            if ( touristCount + Tourists.Count > SelectedTour.Capacity )
            {
                MessageBox.Show($"There isn't enough space for your party in the selected date. Spots left: {SelectedTour.Capacity - touristCount}");
                return false;
            }

            return true;
        }

    }
}
