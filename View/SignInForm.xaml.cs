using BookingApp.Model;
using BookingApp.Repository;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;

namespace BookingApp.View
{
    /// <summary>
    /// Interaction logic for SignInForm.xaml
    /// </summary>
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
            User user = _repository.GetByUsername(Username);

            if (user != null && user.Password == txtPassword.Password)
            {
                string role = user.Role.ToLower();

                switch (role)
                {
                    case "vlasnik":

                        var mobileWindow = new MobileHostWindow(user);
                        mobileWindow.Show();
                        this.Close();
                        break;

                    case "gost":
                        //   var webWindow = new WebHostWindow(user);
                        //   webWindow.Show();
                        this.Close();
                        break;

                    case "turista":
                        //    var touristWindow = new TouristWindow(user);
                        //    touristWindow.Show();
                        this.Close();
                        break;

                    case "vodic":
                        //  var guideWindow = new GuideWindow(user);
                        //  guideWindow.Show();
                        this.Close();
                        break;

                    default:
                        MessageBox.Show("Nepoznata uloga korisnika!");
                        break;
                }
            }
            else
            {
                MessageBox.Show("Pogrešno korisničko ime ili lozinka.");
            }
        }


    }
}
