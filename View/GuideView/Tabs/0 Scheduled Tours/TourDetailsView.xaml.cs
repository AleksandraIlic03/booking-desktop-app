using BookingApp.DTO.GuideDTO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Input;


namespace BookingApp.View
{
    public partial class TourDetailsView : Page
    {
        public TourDTO Tour { get; set; }
        public TourDetailsView(TourDTO tour)
        {
            InitializeComponent();
            DataContext = tour;
        }

        private void ListBox_PreviewMouseWheel(object sender, MouseWheelEventArgs e)
        {
            e.Handled = true;

            var eventArg = new MouseWheelEventArgs(e.MouseDevice, e.Timestamp, e.Delta)
            {
                RoutedEvent = UIElement.MouseWheelEvent,
                Source = sender
            };

            var parent = ((DependencyObject)sender);
            while (parent != null && !(parent is ScrollViewer))
            {
                parent = VisualTreeHelper.GetParent(parent);
            }

            (parent as UIElement)?.RaiseEvent(eventArg);
        }
    }
}
