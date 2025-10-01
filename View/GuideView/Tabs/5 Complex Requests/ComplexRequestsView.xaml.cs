using BookingApp.Utill;
using BookingApp.ViewModels.GuideViewModel;
using System.Windows.Controls;
using System.Windows.Input;

namespace BookingApp.View
{
    public partial class ComplexRequestsView : Page, IKeyboardShortcuts
    {
        private readonly ComplexRequestsViewModel _vm;
        public ComplexRequestsView()
        {
            InitializeComponent();
            _vm = new ComplexRequestsViewModel();
            DataContext = _vm;

            _vm.FocusListRequested += () =>
            {
                if (ComplexRequestsListBox.Items.Count > 0)
                {
                    ComplexRequestsListBox.SelectedIndex = 0;

                    var firstItem = (ListBoxItem)ComplexRequestsListBox.ItemContainerGenerator.ContainerFromIndex(0);
                    if (firstItem != null)
                    {
                        firstItem.Focus();
                        Keyboard.Focus(firstItem);
                    }
                }
            };
        }

        public void ExecuteShortcut(Key key, ModifierKeys modifiers)
        {
            _vm.ExecuteShortcut(key, modifiers);
        }       
    }
}
