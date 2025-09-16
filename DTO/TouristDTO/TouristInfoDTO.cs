using BookingApp.Model.TouristModel;
using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace BookingApp.DTO.TouristDTO
{
    public class TouristInfoDTO : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        private int _id;
        private string _firstName;
        private string _lastName;
        private string _phoneNumber;
        private string _age;

        public int Id
        {
            get => _id;
            set { _id = value; OnPropertyChanged(); }
        }

        public string FirstName
        {
            get => _firstName;
            set { _firstName = value; OnPropertyChanged(); }
        }

        public string LastName
        {
            get => _lastName;
            set { _lastName = value; OnPropertyChanged(); }
        }

        public string PhoneNumber
        {
            get => _phoneNumber;
            set { _phoneNumber = value; OnPropertyChanged(); }
        }

        public string Age
        {
            get => _age;
            set { _age = value; OnPropertyChanged(); }
        }

        public TouristInfoDTO() { }

        public TouristInfoDTO(TouristInfo tourist)
        {
            Id = tourist.Id;
            FirstName = tourist.FirstName;
            LastName = tourist.LastName;
            PhoneNumber = tourist.PhoneNumber;
            Age = tourist.Age;
        }

        public TouristInfo ToModel()
        {
            return new TouristInfo(FirstName, LastName, PhoneNumber, Age)
            {
                Id = this.Id
            };
        }

        private void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public override string ToString()
        {
            return $"{FirstName} {LastName}, Phone: {PhoneNumber}, Age: {Age}";
        }
    }
}
