using BookingApp.Model;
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
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;


namespace BookingApp.View
{
    /// <summary>
    /// Interaction logic for WizardView.xaml
    /// </summary>
    public partial class WizardView : UserControl
    {
        private int _step = 1;
        private User _user;
        private MobileHostWindow _hostWindow;
        public WizardView(User user, MobileHostWindow hostWindow)
        {
            InitializeComponent();
            _user = user;
            _hostWindow = hostWindow;
            UpdateStep();
        }

        private void Next_Click(object sender, RoutedEventArgs e)
        {
            if (_step < 8)
            {
                _step++;
                UpdateStep();
            }
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            if (_step > 1)
            {
                _step--;
                UpdateStep();
            }
        }

        private void Skip_Click(object sender, RoutedEventArgs e)
        {
            _hostWindow.NavigateTo(new OwnerView(_user, _hostWindow));
        }

        private void UpdateStep()
        {
            // Svi step grid-ovi u listu
            var allSteps = new[] { Step1, Step2, Step3, Step4, Step5, Step6, Step7, Step8 };

            // Fade out i sakrij sve
            foreach (var grid in allSteps)
            {
                var fadeOut = new DoubleAnimation(0, TimeSpan.FromMilliseconds(300));
                grid.BeginAnimation(UIElement.OpacityProperty, fadeOut);
                grid.Visibility = Visibility.Collapsed;
            }

            // Izaberi trenutno aktivni korak na osnovu _step
            Grid currentStep = _step switch
            {
                1 => Step1,
                2 => Step2,
                3 => Step3,
                4 => Step4,
                5 => Step5,
                6 => Step6,
                7 => Step7,
                8 => Step8,
                _ => Step1
            };

            currentStep.Visibility = Visibility.Visible;
            var fadeIn = new DoubleAnimation(1, TimeSpan.FromMilliseconds(300));
            currentStep.BeginAnimation(UIElement.OpacityProperty, fadeIn);
        }

        private void Finish_Click(object sender, RoutedEventArgs e)
        {

            _hostWindow.NavigateTo(new OwnerView(_user, _hostWindow));
        }

    }
}
