using BookingApp.Utill;
using BookingApp.ViewModels.GuideViewModel;
using System;
using System.Collections.Generic;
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
    public partial class NormalRequestsView : Page, IKeyboardShortcuts
    {
        private readonly NormalRequestsViewModel _vm;
        public NormalRequestsView()
        {
            InitializeComponent();
            _vm = new NormalRequestsViewModel();
            DataContext = _vm;

            _vm.FocusListRequested += () =>
            {
                if (NormalRequestsListBox.Items.Count > 0)
                {
                    NormalRequestsListBox.SelectedIndex = 0;

                    var firstItem = (ListBoxItem)NormalRequestsListBox.ItemContainerGenerator.ContainerFromIndex(0);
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
