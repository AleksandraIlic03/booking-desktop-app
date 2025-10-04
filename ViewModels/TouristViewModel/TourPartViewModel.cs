using BookingApp.Utill;
using BookingApp.DTO.TouristDTO;
using BookingApp.Model.TouristModel;
using BookingApp.Utill.OwnerUtill;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Input;

namespace BookingApp.ViewModels.TouristViewModel
{
    public class TourPartViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        private string _header;
        public string Header
        {
            get => _header;
            set { _header = value; OnPropertyChanged(nameof(Header)); }
        }

        private string _city = string.Empty;
        public string City
        {
            get => _city;
            set { _city = value; OnPropertyChanged(nameof(City)); }
        }

        private string _country = string.Empty;
        public string Country
        {
            get => _country;
            set { _country = value; OnPropertyChanged(nameof(Country)); }
        }

        private string _language = string.Empty;
        public string Language
        {
            get => _language;
            set { _language = value; OnPropertyChanged(nameof(Language)); }
        }

        private string _description = string.Empty;
        public string Description
        {
            get => _description;
            set { _description = value; OnPropertyChanged(nameof(Description)); }
        }

        private DateTime? _earliest;
        public DateTime? Earliest
        {
            get => _earliest;
            set { _earliest = value; OnPropertyChanged(nameof(Earliest)); }
        }

        private DateTime? _latest;
        public DateTime? Latest
        {
            get => _latest;
            set { _latest = value; OnPropertyChanged(nameof(Latest)); }
        }

        public ObservableCollection<TouristInfo> Tourists { get; } = new ObservableCollection<TouristInfo>();

        // Input polja turista
        private string _newTouristFirstName = string.Empty;
        public string NewTouristFirstName
        {
            get => _newTouristFirstName;
            set { _newTouristFirstName = value; OnPropertyChanged(nameof(NewTouristFirstName)); }
        }

        private string _newTouristLastName = string.Empty;
        public string NewTouristLastName
        {
            get => _newTouristLastName;
            set { _newTouristLastName = value; OnPropertyChanged(nameof(NewTouristLastName)); }
        }

        private string _newTouristAge = string.Empty;
        public string NewTouristAge
        {
            get => _newTouristAge;
            set { _newTouristAge = value; OnPropertyChanged(nameof(NewTouristAge)); }
        }

        private string _newTouristPhone = string.Empty;
        public string NewTouristPhone
        {
            get => _newTouristPhone;
            set { _newTouristPhone = value; OnPropertyChanged(nameof(NewTouristPhone)); }
        }

        public ICommand AddTouristCommand { get; }
        public ICommand RemoveTouristCommand { get; }

        public TourPartViewModel()
        {
            AddTouristCommand = new RelayCommand(_ => AddTourist());
            RemoveTouristCommand = new RelayCommand(t => RemoveTourist(t as TouristInfo));

            // Eksplicitna inicijalizacija na prazno kako bi bili sigurni da svaka instanca počinje prazna
            City = string.Empty;
            Country = string.Empty;
            Language = string.Empty;
            Description = string.Empty;
            Earliest = null;
            Latest = null;
            NewTouristFirstName = string.Empty;
            NewTouristLastName = string.Empty;
            NewTouristAge = string.Empty;
            NewTouristPhone = string.Empty;
        }

        private void AddTourist()
        {
            if (int.TryParse(NewTouristAge, out int age))
            {
                Tourists.Add(new TouristInfo(NewTouristFirstName, NewTouristLastName, NewTouristPhone, age.ToString()));

                // reset input polja
                NewTouristFirstName = string.Empty;
                NewTouristLastName = string.Empty;
                NewTouristAge = string.Empty;
                NewTouristPhone = string.Empty;
            }
        }

        private void RemoveTourist(TouristInfo t)
        {
            if (t != null) Tourists.Remove(t);
        }

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}