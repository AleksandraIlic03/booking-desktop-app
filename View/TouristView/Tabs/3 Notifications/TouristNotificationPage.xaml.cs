using BookingApp.Model.TouristModel;
using BookingApp.Repository.TouristRepository;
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

namespace BookingApp.View.TouristView
{
    /// <summary>
    /// Interaction logic for TouristNotificationPage.xaml
    /// </summary>
    public partial class TouristNotificationPage : Page
    {
        public ObservableCollection<TouristNotification> Notifications { get; set; }
        private readonly TouristNotificationRepository _repository;
        public TouristNotificationPage()
        {
            InitializeComponent();
            this.DataContext = this;
            _repository = new TouristNotificationRepository();
            Notifications = new ObservableCollection<TouristNotification>(
                _repository.GetAll().AsEnumerable().Reverse()
            );
        }
    }
}
