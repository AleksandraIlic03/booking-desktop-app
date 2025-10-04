using BookingApp.DTO.GuestDTO;
using BookingApp.Model;
using BookingApp.Repository.GuestRepository;
using BookingApp.Repository;
using BookingApp.Utill;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using BookingApp.DTO.OwnerDTO;
using System.ComponentModel;
using BookingApp.Service.GuestService;
using BookingApp.Service.OwnerService;
using BookingApp.Model.GuestModel;
using BookingApp.Model.OwnerModel;
using System.Windows;
using BookingApp.Utill.OwnerUtill;
using BookingApp.Repository.OwnerRepository;
using OxyPlot;
using BookingApp.View;
using BookingApp.Utill.GuestUtill;

namespace BookingApp.ViewModels.GuestViewModel
{
    public class DisplayForumsViewModel : INotifyPropertyChanged
    {
        private User _user;
        private readonly ForumService _forumService = new ForumService();
        private readonly ChartService _chartService = new ChartService();
        public ObservableCollection<ForumDTO> OpenForums { get; set; } = new ObservableCollection<ForumDTO>();

        private PlotModel _mostPopularForumPlot;
        public PlotModel MostPopularForumPlot
        {
            get => _mostPopularForumPlot;
            set
            {
                _mostPopularForumPlot = value;
                OnPropertyChanged(nameof(MostPopularForumPlot));
            }
        }
        public ICommand OpenForumCommand { get; }

        public DisplayForumsViewModel(User user)
        {
            _user = user;
            OpenForums = new ObservableCollection<ForumDTO>();
            MostPopularForumPlot = _chartService.LoadMostPopularForums();

            LoadForums();
        }

        public void LoadForums()
        {
            var forums = _forumService.GetAll();

            var forumDTOs = _forumService.MapForumsToDTOs(forums);

            OpenForums.RefreshWith(forumDTOs, f => f.CreateAt, descending: true);
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

    }
}
