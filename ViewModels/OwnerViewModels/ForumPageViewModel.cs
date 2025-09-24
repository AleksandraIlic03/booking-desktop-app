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
        public ICommand SelectCommentCommand { get; set; }

        private GuestComment _selectedComment;
        private string _replyPrefix;
        public string ReplyPrefix
        {
            get => _replyPrefix;
            set { _replyPrefix = value; OnPropertyChanged(nameof(ReplyPrefix)); }
        }


        private bool _isSelected;
        public bool IsSelected
        {
            get => _isSelected;
            set { _isSelected = value; OnPropertyChanged(nameof(IsSelected)); }
        }

        private GuestComment _selectedGuestComment;
        public GuestComment SelectedGuestComment
        {
            get => _selectedGuestComment;
            set { _selectedGuestComment = value; OnPropertyChanged(nameof(SelectedGuestComment)); }
        }
        private string _newCommentText = "Unesite komentar";
        public string NewCommentText
        {
            get => _newCommentText;
            set
            {
                if (_newCommentText != value)
                {
                    _newCommentText = value;
                    OnPropertyChanged(nameof(NewCommentText));
                }
            }
        }
        public ICommand SelectGuestCommentCommand { get; }
        public ForumPageViewModel()
        {
            GuestComments = new ObservableCollection<GuestComment>
            {
                new GuestComment { GuestName = "Petar", CommentText = "Lokacija je super, dolazimo opet!" },
                new GuestComment { GuestName = "Ana", CommentText = "Sve pohvale za vlasnika." },
                new GuestComment { GuestName = "Marko", CommentText = "Nije bilo higijenski.", NotVisited = "Nije bio na lokaciji" },

                new GuestComment { GuestName = "Stanko", CommentText = "Sve korektno!" },
                new GuestComment { GuestName = "Vukasin", CommentText = "Sve pohvale." },
                new GuestComment { GuestName = "Mirko", CommentText = "Nije bilo parkinga nigde.", NotVisited = "Nije bio na lokaciji" }
            };

            SelectGuestCommentCommand = new RelayCommand(obj =>
            {
                if (obj is GuestComment comment)
                    SelectGuestComment(comment);
            });


            ReportCommentCommand = new RelayCommand(obj =>
            {
                if (obj is GuestComment comment)
                {
                    if (!comment.CanReport)
                    {
                        System.Windows.MessageBox.Show(
                            "Korisnik je bio na lokaciji ili ste već prijavili ovaj komentar.",
                            "Prijava onemogućena",
                            System.Windows.MessageBoxButton.OK,
                            System.Windows.MessageBoxImage.Warning);
                        return;
                    }

                    comment.ReportCount++;
                    comment.HasReported = true;

                    System.Windows.MessageBox.Show(
                        "Uspešno ste prijavili korisnika.",
                        "Prijava",
                        System.Windows.MessageBoxButton.OK,
                        System.Windows.MessageBoxImage.Information);
                }
            });



            OwnerComments = new ObservableCollection<OwnerComment>
            {
              
            };

            ReportCommentCommand = new RelayCommand(obj =>
            {
                if (obj is GuestComment comment)
                {
                    comment.ReportCount++; 
                    comment.HasReported = true;
                }
            });
            SelectCommentCommand = new RelayCommand(obj =>
            {
                if (obj is GuestComment comment)
                {
                    _selectedComment = comment;
                    foreach (var c in GuestComments)
                        c.IsSelected = false;

                    comment.IsSelected = true;
                    ReplyPrefix = $"Odgovor korisniku {comment.GuestName}: ";
                }
            });

            PostCommentCommand = new RelayCommand(obj =>
            {
                string text = NewCommentText;

                if (!string.IsNullOrWhiteSpace(text) && text != "Unesite komentar")
                {
                    OwnerComments.Add(new OwnerComment
                    {
                        OwnerName = "Vanja",
                        RepliedToGuestName = SelectedGuestComment?.GuestName ?? "",
                        CommentText = text
                    });

                  
                    NewCommentText = "Unesite komentar";
                }
            });




        }



        public void SelectGuestComment(GuestComment comment)
        {
            foreach (var c in GuestComments)
                c.IsSelected = false;

            comment.IsSelected = true;
            _selectedComment = comment;

            SelectedGuestComment = comment;

            ReplyPrefix = $"Odgovor korisniku {comment.GuestName}: ";
        }

        public void SelectOwnerComment(OwnerComment comment)
        {
            foreach (var c in OwnerComments) c.IsSelected = false;
            comment.IsSelected = true;
        }






        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    public class GuestComment : INotifyPropertyChanged
    {
        public string GuestName { get; set; }
        public string CommentText { get; set; }

        private int _reportCount;
        public int ReportCount
        {
            get => _reportCount;
            set
            {
                if (_reportCount != value)
                {
                    _reportCount = value;
                    OnPropertyChanged(nameof(ReportCount));
                }
            }
        }

        private string _notVisited;
        public string NotVisited
        {
            get => _notVisited;
            set
            {
                if (_notVisited != value)
                {
                    _notVisited = value;
                    OnPropertyChanged(nameof(NotVisited));
                    OnPropertyChanged(nameof(CanReport));
                }
            }
        }

        public bool CanReport => !HasReported && NotVisited == "Nije bio na lokaciji";

        private bool _hasReported;
        public bool HasReported
        {
            get => _hasReported;
            set
            {
                if (_hasReported != value)
                {
                    _hasReported = value;
                    OnPropertyChanged(nameof(HasReported));
                    OnPropertyChanged(nameof(CanReport));
                }
            }
        }

        private bool _isSelected;
        public bool IsSelected
        {
            get => _isSelected;
            set { _isSelected = value; OnPropertyChanged(nameof(IsSelected)); }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string prop) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
    }

    public class OwnerComment : INotifyPropertyChanged
    {
        public string OwnerName { get; set; } 
        public string CommentText { get; set; }
        public string RepliedToGuestName { get; set; } 

        public string DisplayText => $"Odgovorila si: {OwnerName}\n{RepliedToGuestName}\n{CommentText}";

        private bool _isSelected;
        public bool IsSelected
        {
            get => _isSelected;
            set { _isSelected = value; OnPropertyChanged(nameof(IsSelected)); }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string prop) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
    }


}
