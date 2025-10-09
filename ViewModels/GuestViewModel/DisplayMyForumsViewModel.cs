using BookingApp.DTO.GuestDTO;
using BookingApp.Model;
using BookingApp.Utill;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using System.ComponentModel;
using BookingApp.Service.GuestService;
using BookingApp.Model.OwnerModel;
using BookingApp.Utill.GuestUtill;
using BookingApp.Repository;

namespace BookingApp.ViewModels.GuestViewModel
{
    public class DisplayMyForumsViewModel : INotifyPropertyChanged
    {
        public ICommand CloseForumCommand { get; }
        public ICommand ReOpenForumCommand { get; }

        private User _user;
        private readonly ForumService _forumService = new ForumService();
        private readonly UserRepository _userRepository = new UserRepository();
        public ObservableCollection<ForumDTO> OpenForums { get; set; } = new ObservableCollection<ForumDTO>();

        public Image ProfilePhoto;
        public ICommand OpenForumCommand { get; }

        public DisplayMyForumsViewModel(User user)
        {
            _user = _userRepository.GetById(user.Id);
            CloseForumCommand = new RelayCommand<ForumDTO>(CloseForum);
            ReOpenForumCommand = new RelayCommand<ForumDTO>(ReOpenForum);

            LoadMyForums();
        }
        private void CloseForum(ForumDTO forumDTO)
        {
            var forumToClose = _forumService.GetById(forumDTO.Id);
            if (forumToClose != null)
            {
                forumToClose.IsClosed = true;
                _forumService.Update(forumToClose);
                forumDTO.IsClosed = true;
                OnPropertyChanged(nameof(OpenForums));
            }
        }
        private void ReOpenForum(ForumDTO forumDTO)
        {
            var forumToReopen = _forumService.GetById(forumDTO.Id);
            if (forumToReopen != null)
            {
                forumToReopen.IsClosed = false;
                _forumService.Update(forumToReopen);
                forumDTO.IsClosed = false;
                OnPropertyChanged(nameof(OpenForums));
            }
        }
        public void LoadMyForums()
        {
            var forums = _forumService.GetAll()
                                         .Where(f => f.CreatorId == _user.Id)
                                         .ToList();
            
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
