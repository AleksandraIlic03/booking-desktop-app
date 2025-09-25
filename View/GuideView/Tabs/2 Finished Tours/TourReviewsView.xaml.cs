using BookingApp.DTO.GuideDTO;
using BookingApp.Utill;
using BookingApp.ViewModels;
using System.Windows.Controls;
using System.Windows.Input;

namespace BookingApp.View
{
    public partial class TourReviewsView : Page, IKeyboardShortcuts
    {
        public readonly TourReviewsViewModel _vm;
        public TourReviewsView(TourExecutionDTO execution)
        {
            InitializeComponent();
            _vm = new TourReviewsViewModel(execution);
            DataContext = _vm;

            _vm.FocusListRequested += () =>
            {
                if (ListBoxReviews.Items.Count > 0)
                {
                    ListBoxReviews.SelectedIndex = 0;

                    var firstItem = (ListBoxItem)ListBoxReviews.ItemContainerGenerator.ContainerFromIndex(0);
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
