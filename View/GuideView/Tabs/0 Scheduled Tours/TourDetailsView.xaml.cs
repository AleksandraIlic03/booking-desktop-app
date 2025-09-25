using BookingApp.DTO.GuideDTO;
using BookingApp.ViewModels;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace BookingApp.View
{
    public partial class TourDetailsView : Page
    {
        public TourDetailsView(TourDTO tour)
        {
            InitializeComponent();
            DataContext = new TourDetailsViewModel(tour);
        }
        private void ListBox_PreviewMouseWheel(object sender, MouseWheelEventArgs e)
        {
            e.Handled = true;

            ScrollViewer parentScrollViewer = null;
            DependencyObject parent = (DependencyObject)sender;
            while (parent != null && parentScrollViewer == null)
            {
                parent = VisualTreeHelper.GetParent(parent);
                if (parent is ScrollViewer sv)
                    parentScrollViewer = sv;
            }

            if (parentScrollViewer != null)
            {
                parentScrollViewer.ScrollToVerticalOffset(parentScrollViewer.VerticalOffset - e.Delta);
            }
        }

    }
}
