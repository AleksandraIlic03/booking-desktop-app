using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows;

namespace BookingApp.ViewModels
{
    public class ForumViewModel
    {
        public ObservableCollection<ForumPostItemViewModel> ForumPosts { get; set; }

        public ICollectionView ForumPostsView { get; }

        public ICommand OpenForumCommand { get; }

        public ForumViewModel()
        {
            ForumPosts = new ObservableCollection<ForumPostItemViewModel>();
            InitializeData();

            OpenForumCommand = new RelayCommand(OpenForum);

            ForumPostsView = CollectionViewSource.GetDefaultView(ForumPosts);
        }

        private void InitializeData()
        {
            ForumPosts.Add(new ForumPostItemViewModel
            {
                Status = "",
                Location = "BEOGRAD",
                OwnerComments = 12,
                GuestComments = 22,
                CommentText = "Možete ostaviti komentar."
            });

            ForumPosts.Add(new ForumPostItemViewModel
            {
                Status = "KORISTAN",
                Location = "NOVI SAD",
                OwnerComments = 4,
                GuestComments = 10,
                CommentText = "Možete ostaviti komentar."
            });

            ForumPosts.Add(new ForumPostItemViewModel
            {
                Status = "",
                Location = "KOPAONIK",
                OwnerComments = 2,
                GuestComments = 5,
                CommentText = "Omogucen samo pregled"
            });



            ForumPosts.Add(new ForumPostItemViewModel
            {
                Status = "KORISTAN",
                Location = "LESKOVAC",
                OwnerComments = 5,
                GuestComments = 10,
                CommentText = "Možete ostaviti komentar."
            });

            ForumPosts.Add(new ForumPostItemViewModel
            {
                Status = "",
                Location = "PANCEVO",
                OwnerComments = 2,
                GuestComments = 14,
                CommentText = "Omogucen samo pregled"
            });
        }

        public void FilterByLocation(string searchText)
        {
            if (string.IsNullOrWhiteSpace(searchText))
            {
                ForumPostsView.Filter = null;
            }
            else
            {
                ForumPostsView.Filter = obj =>
                {
                    if (obj is ForumPostItemViewModel post)
                        return post.Location.IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0;
                    return false;
                };
            }
            ForumPostsView.Refresh();
        }

        private void OpenForum(object parameter)
        {
            if (parameter is ForumPostItemViewModel post)
            {
              
            }
        }
    }

    public class ForumPostItemViewModel
    {
        public string Status { get; set; }          
        public string Location { get; set; }           
        public int OwnerComments { get; set; }          
        public int GuestComments { get; set; }          
        public string CommentText { get; set; }      

        public string CommentsInfo => $"Vlasnika: {OwnerComments}, Gostiju: {GuestComments}";
    }

    public class RelayCommand : ICommand
    {
        private readonly Action<object> _execute;
        private readonly Predicate<object> _canExecute;

        public event EventHandler CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }

        public RelayCommand(Action<object> execute, Predicate<object> canExecute = null)
        {
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }

        public bool CanExecute(object parameter) => _canExecute == null || _canExecute(parameter);

        public void Execute(object parameter) => _execute(parameter);
    }
}