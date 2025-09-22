using BookingApp.Model;
using BookingApp.Utill; 
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Input;

namespace BookingApp.ViewModels
{
    public class ForumPageViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<GuestComment> GuestComments { get; set; }
        public ObservableCollection<OwnerComment> OwnerComments { get; set; }
        public ICommand ReportCommentCommand { get; set; }
        public ICommand PostCommentCommand { get; set; }

        public ForumPageViewModel()
        {
            GuestComments = new ObservableCollection<GuestComment>
            {
                new GuestComment { GuestName = "Petar", CommentText = "Lokacija je super!", ReportCount = 0, NotVisited = "" },
                new GuestComment { GuestName = "Ana", CommentText = "Nije bilo higijenski.", ReportCount = 2, NotVisited = "" },
                new GuestComment { GuestName = "Marko", CommentText = "Gosti nisu bili tu.", ReportCount = 0, NotVisited = "Nije bio na lokaciji" }
            };

            OwnerComments = new ObservableCollection<OwnerComment>
            {
                new OwnerComment { OwnerName = "Vlasnik1", CommentText = "Hvala na komentaru!" },
                new OwnerComment { OwnerName = "Vlasnik2", CommentText = "Radimo na poboljšanju." }
            };

            ReportCommentCommand = new RelayCommand(obj =>
            {
                if (obj is GuestComment comment)
                {
                    comment.ReportCount++;
                }
            });

            PostCommentCommand = new RelayCommand(obj =>
            {
                string text = obj as string;
                if (!string.IsNullOrEmpty(text) && text != "Unesite komentar")
                {
                    OwnerComments.Add(new OwnerComment
                    {
                        OwnerName = "Trenutni korisnik",
                        CommentText = text
                    });
                }
            });
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    public class GuestComment : INotifyPropertyChanged
    {
        private string _guestName;
        private string _commentText;
        private int _reportCount;
        private string _notVisited;

        public string GuestName
        {
            get => _guestName;
            set
            {
                _guestName = value;
                OnPropertyChanged(nameof(GuestName));
            }
        }

        public string CommentText
        {
            get => _commentText;
            set
            {
                _commentText = value;
                OnPropertyChanged(nameof(CommentText));
            }
        }

        public int ReportCount
        {
            get => _reportCount;
            set
            {
                _reportCount = value;
                OnPropertyChanged(nameof(ReportCount));
            }
        }

        public string NotVisited
        {
            get => _notVisited;
            set
            {
                _notVisited = value;
                OnPropertyChanged(nameof(NotVisited));
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    public class OwnerComment : INotifyPropertyChanged
    {
        private string _ownerName;
        private string _commentText;

        public string OwnerName
        {
            get => _ownerName;
            set
            {
                _ownerName = value;
                OnPropertyChanged(nameof(OwnerName));
            }
        }

        public string CommentText
        {
            get => _commentText;
            set
            {
                _commentText = value;
                OnPropertyChanged(nameof(CommentText));
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}