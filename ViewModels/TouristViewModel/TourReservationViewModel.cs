using BookingApp.DTO.GuideDTO;
using BookingApp.DTO.TouristDTO;
using BookingApp.Localization;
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
using System.Windows;

namespace BookingApp.ViewModels.TouristViewModel
{
    public class TourReservationViewModel : INotifyPropertyChanged
    {
        private readonly TourReservationRepository _repository;

        public TourDTO SelectedTour { get; }
        public ObservableCollection<DateTime> AvailableDates { get; }
        public ObservableCollection<TouristInfoDTO> Tourists { get; } = new();

        private TouristInfoDTO _selectedTourist;
        public TouristInfoDTO SelectedTourist
        {
            get => _selectedTourist;
            set { _selectedTourist = value; OnPropertyChanged(); }
        }

        private string _firstName;
        public string FirstName { get => _firstName; set { _firstName = value; OnPropertyChanged(); } }

        private string _lastName;
        public string LastName { get => _lastName; set { _lastName = value; OnPropertyChanged(); } }

        private string _phoneNumber;
        public string PhoneNumber { get => _phoneNumber; set { _phoneNumber = value; OnPropertyChanged(); } }

        private string _age;
        public string Age { get => _age; set { _age = value; OnPropertyChanged(); } }

        private DateTime _selectedDate;
        public DateTime SelectedDate { get => _selectedDate; set { _selectedDate = value; OnPropertyChanged(); } }

        public TourReservationViewModel(TourDTO selected)
        {
            SelectedTour = selected;
            _repository = new TourReservationRepository();
            AvailableDates = new ObservableCollection<DateTime>(selected.StartTimes);
        }

        public void AddTourist()
        {
            if (string.IsNullOrWhiteSpace(FirstName) ||
                string.IsNullOrWhiteSpace(LastName) ||
                string.IsNullOrWhiteSpace(PhoneNumber) ||
                string.IsNullOrWhiteSpace(Age))
            {
                MessageBox.Show(TranslationSource.Instance["FillFields"]);
                return;
            }

            if (!long.TryParse(PhoneNumber, out _) || !int.TryParse(Age, out _))
            {
                MessageBox.Show(TranslationSource.Instance["MustBeNumeric"]);
                return;
            }

            var tourist = new TouristInfo(FirstName, LastName, PhoneNumber, Age);
            Tourists.Add(new TouristInfoDTO(tourist));

            FirstName = LastName = PhoneNumber = Age = string.Empty;
        }

        public void RemoveTourist()
        {
            if (SelectedTourist != null)
                Tourists.Remove(SelectedTourist);
        }

        public bool ReserveTour(Action<string, Tour> showAlternatives)
        {
            if (Tourists.Count == 0)
            {
                MessageBox.Show(TranslationSource.Instance["LeastOneTourist"]);
                return false;
            }

            if (!CheckIfAvailable(showAlternatives))
                return false;

            var reservation = new Model.TourReservation(
                SelectedTour.Id, Tourists.Select(t => t.ToModel()).ToList(), SelectedDate, Tourists.Count);

            _repository.Save(reservation);
            MessageBox.Show(TranslationSource.Instance["SuccessReservation"]);
            return true;
        }

        private bool CheckIfAvailable(Action<string, Tour> showAlternatives)
        {
            if (Tourists.Count > SelectedTour.Capacity)
            {
                MessageBox.Show(string.Format(TranslationSource.Instance["CannotReserveMoreThan"], SelectedTour.Capacity));
                return false;
            }

            var allReservations = _repository.GetAll();
            int touristCount = allReservations
                .Where(r => r.TourId == SelectedTour.Id && r.ReservationDate.Date == SelectedDate.Date)
                .Sum(r => r.TouristCount);

            if (touristCount == SelectedTour.Capacity)
            {
                MessageBox.Show(TranslationSource.Instance["FullyBookedTour"]);
                showAlternatives?.Invoke(SelectedTour.Location.Country, SelectedTour.ToModel());
                return false;
            }

            if (touristCount + Tourists.Count > SelectedTour.Capacity)
            {
                int spotsLeft = SelectedTour.Capacity - touristCount;
                MessageBox.Show(string.Format(TranslationSource.Instance["NotEnoughSpace"], spotsLeft));
                return false;
            }

            return true;
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string n = "") =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(n));
    }
}
