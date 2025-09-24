using BookingApp.DTO.GuideDTO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;

namespace BookingApp.View
{
    public partial class ExecutionDetailsView : Page
    {
        public TourExecutionDTO Execution { get; set; }
        public ExecutionDetailsView(TourExecutionDTO execution)
        {
            InitializeComponent();
            Execution = execution;
            DataContext = this;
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

        private void KeyPointStackPanel_Loaded(object sender, RoutedEventArgs e)
        {
            if (sender is StackPanel sp && sp.DataContext is KeyPointDTO kp)
            {
                var ellipse = sp.Children.OfType<Ellipse>().FirstOrDefault();
                if (ellipse != null)
                {
                    ellipse.Fill = Execution?.VisitedKeyPoints != null &&
                                   Execution.VisitedKeyPoints.Any(vkp => vkp.Name == kp.Name)
                                   ? Brushes.Lime
                                   : Brushes.Red;
                }
            }
        }
    }
}
