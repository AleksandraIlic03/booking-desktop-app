using BookingApp.Model.GuideModel;
using BookingApp.Model.TouristModel;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
using Microsoft.Win32;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using BookingApp.Repository.TouristRepository;
using System.IO;
using System.Windows.Media.Imaging;
using BookingApp.DTO.GuideDTO;

namespace BookingApp.View
{
    /// <summary>
    /// Interaction logic for TourRatingForm.xaml
    /// </summary>
    public partial class TourRatingForm : Window, INotifyPropertyChanged
    {
        public TourExecutionDTO SelectedTourExecution { get; set; }

        private TourReviewRepository _repository = new TourReviewRepository();

        private BitmapImage emptyStar = new BitmapImage(new Uri("pack://application:,,,/Resources/Images/empty_star.png"));
        private BitmapImage filledStar = new BitmapImage(new Uri("pack://application:,,,/Resources/Images/star.png"));

        public event PropertyChangedEventHandler PropertyChanged;

        private Dictionary<string, int> Ratings = new Dictionary<string, int>();

        public TourRatingForm(TourExecutionDTO selectedTourExecution)
        {
            InitializeComponent();
            DataContext = this;

            SelectedTourExecution = selectedTourExecution;
            InitRating(GuideKnowledgePanel, "Guide knowledge");
            InitRating(GuideLanguagePanel, "Guide language");
            InitRating(TourLikeabilityPanel, "Tour likeability");
        }
        private void InitRating(StackPanel panel, string key)
        {
            ResetStars(panel, 0);
            Ratings[key] = 0; // default
            panel.Tag = key;  // store the key inside the panel
        }
        private void ResetStars(StackPanel panel, int rating)
        {
            for (int i = 0; i < panel.Children.Count; i++)
            {
                var star = (Image)panel.Children[i];
                star.Source = i < rating ? filledStar : emptyStar;
            }
        }
        private void Star_Click(object sender, MouseButtonEventArgs e)
        {
            var clickedStar = (Image)sender;
            var parentPanel = (StackPanel)clickedStar.Parent;

            int starIndex = parentPanel.Children.IndexOf(clickedStar);
            int rating = starIndex + 1;

            ResetStars(parentPanel, rating);

            // Save rating for this category
            string key = (string)parentPanel.Tag;
            Ratings[key] = rating;
        }

        
        private void Browse_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog();
            dlg.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";
            dlg.Multiselect = true;
            if (dlg.ShowDialog() == true)
            {
                string selectedFilesText = string.Join(";", dlg.FileNames);
                PicturePathBox.Text = selectedFilesText;
            }
        }

        private void Submit_Click(object sender, RoutedEventArgs e)
        {
            string comments = CommentsBox.Text;
            string picturePath = PicturePathBox.Text;

            if (!IsHostPresent())
            {
                MessageBox.Show("You cannot submit a review if you didn't come to the tour!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            else
            {
                TourReview review = new TourReview(SelectedTourExecution.Id, SelectedTourExecution.ToModel().TouristAttendances.First().Tourist,
                    SelectedTourExecution.ToModel().TouristAttendances.First().JoinedAt, Ratings["Guide knowledge"],
                    Ratings["Guide language"], Ratings["Tour likeability"], comments,picturePath, true);

                _repository.Save(review);

                MessageBox.Show("Thank you for your feedback!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
            }

            Close();
        }

        private bool IsHostPresent()
        {
            var HostAttendance = SelectedTourExecution.Tourists.FirstOrDefault(); // Assuming the first tourist is the host
            foreach (var touristAttendance in SelectedTourExecution.TouristAttendances)
            {
                if (touristAttendance.Tourist.Id == HostAttendance?.Id)
                {
                    return true;
                }
            }
            return false;
        }

        private void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
