using BookingApp.DTO.GuideDTO;
using BookingApp.Model;
using BookingApp.Service.GuideService;
using BookingApp.Utill;
using BookingApp.ViewModels;
using System.ComponentModel;
using System.Windows;
using System.Windows.Input;

namespace BookingApp.View
{
    public partial class GuideHomeView : Window, INotifyPropertyChanged
    {
        private readonly GuideHomeViewModel _vm;

        private string _dateAndTime;
        public string DateAndTime
        {
            get => _dateAndTime;
            private set
            {
                if (_dateAndTime != value)
                {
                    _dateAndTime = value;
                    OnPropertyChanged(nameof(DateAndTime));
                }
            }
        }

        public GuideHomeView(UserDTO user)
        {
            InitializeComponent();

            Navigator.Initialize(MainFrame);

            _vm = new GuideHomeViewModel(user);
            DataContext = _vm;

            _vm.OnTabChange += ChangeTab;
            _vm.OnMinimize += () => this.WindowState = WindowState.Minimized;
            _vm.OnClose += () => this.Close();
            _vm.OnResize += () =>
            {
                this.WindowState = this.WindowState == WindowState.Maximized
                    ? WindowState.Normal
                    : WindowState.Maximized;
            };

            _vm.ChangeTabCommand.Execute(0);
        }

        private void ChangeTab(int tabNum)
        {
            if (tabNum == 0)
                MenuFrame.Navigate(new ToursMenuView());
            if (tabNum == 1)
                MenuFrame.Navigate(new RequestsMenuView());
        }
        private void TitleBar_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton == MouseButton.Left)
                this.DragMove();
        }
        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Escape)
            {
                _vm.StartDemoCommand.Execute(null);
            }
            if (e.Key == Key.Q && Keyboard.Modifiers == ModifierKeys.Control)
            {
                this.Close();
            }
            if (e.Key == Key.L && Keyboard.Modifiers == ModifierKeys.Control)
            {
                _vm.LogOutCommand.Execute(null);
            }
            if (e.Key == Key.F1)
            {
                if (MenuFrame.Content is ToursMenuView toursView && toursView.DataContext is ToursMenuViewModel vm)
                {
                    vm.ChangeTabCommand.Execute(0);
                }
                else
                {
                    _vm.ChangeTabCommand.Execute(0);
                    MenuFrame.Dispatcher.InvokeAsync(() =>
                    {
                        if (MenuFrame.Content is ToursMenuView newView && newView.DataContext is ToursMenuViewModel newVm)
                            newVm.ChangeTabCommand.Execute(0);
                    });
                }
            }
            if (e.Key == Key.F2)
            {
                if (MenuFrame.Content is ToursMenuView toursView && toursView.DataContext is ToursMenuViewModel vm)
                {
                    vm.ChangeTabCommand.Execute(1);
                }
                else
                {
                    _vm.ChangeTabCommand.Execute(0);
                    MenuFrame.Dispatcher.InvokeAsync(() =>
                    {
                        if (MenuFrame.Content is ToursMenuView newView && newView.DataContext is ToursMenuViewModel newVm)
                            newVm.ChangeTabCommand.Execute(1);
                    });
                }
            }
            if (e.Key == Key.F3)
            {
                if (MenuFrame.Content is ToursMenuView toursView && toursView.DataContext is ToursMenuViewModel vm)
                {
                    vm.ChangeTabCommand.Execute(2);
                }
                else
                {
                    _vm.ChangeTabCommand.Execute(0);
                    MenuFrame.Dispatcher.InvokeAsync(() =>
                    {
                        if (MenuFrame.Content is ToursMenuView newView && newView.DataContext is ToursMenuViewModel newVm)
                            newVm.ChangeTabCommand.Execute(2);
                    });
                }
            }
            if (e.Key == Key.F4)
            {
                if (MenuFrame.Content is RequestsMenuView requestsView && requestsView.DataContext is RequestsMenuViewModel vm)
                {
                    vm.ChangeTabCommand.Execute(0);
                }
                else
                {
                    _vm.ChangeTabCommand.Execute(1);
                    MenuFrame.Dispatcher.InvokeAsync(() =>
                    {
                        if (MenuFrame.Content is RequestsMenuView newView && newView.DataContext is RequestsMenuViewModel newVm)
                            newVm.ChangeTabCommand.Execute(0);
                    });
                }
            }
            if (e.Key == Key.F5)
            {
                if (MenuFrame.Content is RequestsMenuView requestsView && requestsView.DataContext is RequestsMenuViewModel vm)
                {
                    vm.ChangeTabCommand.Execute(1);
                }
                else
                {
                    _vm.ChangeTabCommand.Execute(1);
                    MenuFrame.Dispatcher.InvokeAsync(() =>
                    {
                        if (MenuFrame.Content is RequestsMenuView newView && newView.DataContext is RequestsMenuViewModel newVm)
                            newVm.ChangeTabCommand.Execute(1);
                    });
                }
            }
            if (e.Key == Key.F6)
            {
                if (MenuFrame.Content is RequestsMenuView requestsView && requestsView.DataContext is RequestsMenuViewModel vm)
                {
                    vm.ChangeTabCommand.Execute(2);
                }
                else
                {
                    _vm.ChangeTabCommand.Execute(1);
                    MenuFrame.Dispatcher.InvokeAsync(() =>
                    {
                        if (MenuFrame.Content is RequestsMenuView newView && newView.DataContext is RequestsMenuViewModel newVm)
                            newVm.ChangeTabCommand.Execute(2);
                    });
                }
            }
            if (MainFrame.Content is IKeyboardShortcuts shortcutsPage)
            {
                shortcutsPage.ExecuteShortcut(e.Key, Keyboard.Modifiers);
            }
        }
        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
