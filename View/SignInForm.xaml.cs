using BookingApp.Model;
using BookingApp.Repository;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;

namespace BookingApp.View
{

    public partial class SignInForm : Window
    {
        private readonly UserRepository _repository;
        private string _username;
        public string Username
        {
            get => _username;
            set
            {
                if (value != _username)
                {
                    _username = value;
                    OnPropertyChanged();
                }
            }
        }
        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        public SignInForm()
        {
            InitializeComponent();
            DataContext = this;
            _repository = new UserRepository();
        }
        private void SignIn(object sender, RoutedEventArgs e)
        {
            var user = _repository.GetByUsername(Username);
            if (!ValidateUser(user, txtPassword.Password))
            {
                MessageBox.Show("Pogrešno korisničko ime ili lozinka.");
                return;
            }
            OpenWindowForRole(user.Role.ToLower(), user);
        }
        private bool ValidateUser(User user, string password)
        {
            return user != null && user.Password == password;
        }
        private void OpenWindowForRole(string role, User user)
        {
            Window window = role switch
            {
                "vlasnik" => new MobileHostWindow(user),
                "gost" => new WebHostWindow(user),
                "turista" => new TouristHome(new UserDTO(user)),
                "vodic" => new GuideHomeView(new UserDTO(user)),
                _ => null
            };
            if (window != null)
            {
                window.Show();
                this.Close();
            }
            else
            {
                MessageBox.Show("Nepoznata uloga korisnika!");
            }
        }
    }
}
