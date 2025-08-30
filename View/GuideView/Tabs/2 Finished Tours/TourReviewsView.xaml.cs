using BookingApp.Model.GuideModel;
using BookingApp.Model.TouristModel;
using BookingApp.Repository.GuideRepository;
using BookingApp.Repository.TouristRepository;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace BookingApp.View
{

    public partial class TourReviewsView : Page
    {

        public ObservableCollection<TourReview> Reviews { get; set; } = new();

        private readonly TourReviewRepository _reviewRepository;

        public TourReview SelectedReview { get; set; }
        public TourExecution SelectedExecution { get; set; }
        public TourReviewsView(TourExecution selectedExecution)
        {
            InitializeComponent();
            DataContext = this;
            _reviewRepository = new TourReviewRepository();
            SelectedExecution = selectedExecution;
            LoadReviews();
        }

        private void LoadReviews()
        {
            var tourReviews = new ObservableCollection<TourReview>(_reviewRepository.GetByExecutionId(SelectedExecution.Id));

            Reviews.Clear();
            foreach (var review in tourReviews)
            {
                Reviews.Add(review);
            }
        }

        private void MarkButtonClick(object sender, RoutedEventArgs e)
        {
            if (SelectedReview != null)
            {
                SelectedReview.IsValid = !SelectedReview.IsValid;
                _reviewRepository.Save(SelectedReview);
                LoadReviews();
            }
        }
    }

    public class StarImageConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            int fullStars = System.Convert.ToInt32(value);
            int emptyStars = 5 - fullStars;

            var images = new List<string>();

            for (int i = 0; i < fullStars; i++)
                images.Add("/Resources/Images/star.png");

            for (int i = 0; i < emptyStars; i++)
                images.Add("/Resources/Images/gray_star.png");

            return images;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }

    public class ValidityToTextConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return (value is bool b && b) ? "VALID" : "INVALID";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }

    public class ValidityToBrushConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return (value is bool b && b) ? Brushes.LimeGreen : Brushes.Red;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }
}
