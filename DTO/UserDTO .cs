using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace BookingApp.Model
{
    public class UserDTO : INotifyPropertyChanged
    {
        private int _id;
        public int Id
        {
            get => _id;
            set { if (_id != value) { _id = value; OnPropertyChanged(); } }
        }
        private string _username;
        public string Username
        {
            get => _username;
            set { if (_username != value) { _username = value; OnPropertyChanged(); } }
        }
        private string _password;
        public string Password
        {
            get => _password;
            set { if (_password != value) { _password = value; OnPropertyChanged(); } }
        }

        private string _role;
        public string Role
        {
            get => _role;
            set { if (_role != value) { _role = value; OnPropertyChanged(); } }
        }
        public UserDTO() { }
        public UserDTO(User user)
        {
            Id = user.Id;
            Username = user.Username;
            Password = user.Password;
            Role = user.Role;
        }
        public User ToUser()
        {
            return new User
            {
                Id = this.Id,
                Username = this.Username,
                Password = this.Password,
                Role = this.Role
            };
        }
        public static UserDTO FromDTO(User user)
        {
            return new UserDTO
            {
                Id = user.Id,
                Username = user.Username,
                Password = user.Password,
                Role = user.Role
            };
        }
        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
