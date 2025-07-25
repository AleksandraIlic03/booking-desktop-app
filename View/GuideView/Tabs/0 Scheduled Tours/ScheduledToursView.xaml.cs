using BookingApp.Model;
using BookingApp.Model.GuideModel;
using BookingApp.Repository.GuideRepository;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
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
    public partial class ScheduledToursView : Page
    {
        public static ObservableCollection<Tour> Tours { get; set; } = new();
        public Tour SelectedTour { get; set; }
        public User LoggedInUser { get; set; }

        private readonly TourRepository _repository;

        public ScheduledToursView(User user)
        {
            InitializeComponent();
            DataContext = this;
            LoggedInUser = user;
            _repository = new TourRepository();
            Tours = new ObservableCollection<Tour>(_repository.GetByUser(user));
        }

        private void ShowCreateTourForm(object sender, RoutedEventArgs e)
        {
            TourForm createTourForm = new TourForm(LoggedInUser.Id);
            createTourForm.Show();
        }

        private void ShowViewTourForm(object sender, RoutedEventArgs e)
        {
            if (SelectedTour != null)
            {
                TourForm viewTourForm = new TourForm(SelectedTour);
                viewTourForm.Show();
            }
        }
    }
}
