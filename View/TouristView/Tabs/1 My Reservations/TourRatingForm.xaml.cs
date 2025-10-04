using BookingApp.DTO.GuideDTO;
using BookingApp.Localization;
using BookingApp.Model.GuideModel;
using BookingApp.Model.TouristModel;
using BookingApp.Repository.TouristRepository;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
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
using System.Windows.Media.Imaging;

namespace BookingApp.View
{
    /// <summary>
    /// Interaction logic for TourRatingForm.xaml
    /// </summary>
    public partial class TourRatingForm : Window, INotifyPropertyChanged
    {
        public TourExecutionDTO SelectedTourExecution { get; set; }

        private TourReviewRepository _repository = new TourReviewRepository();

        private ObservableCollection<BitmapImage> _pictures = new ObservableCollection<BitmapImage>();

        private List<string> _picturePaths = new List<string>();


        private BitmapImage emptyStar = new BitmapImage(new Uri("pack://application:,,,/Resources/Images/empty_star.png"));
        private BitmapImage filledStar = new BitmapImage(new Uri("pack://application:,,,/Resources/Images/star.png"));

        public event PropertyChangedEventHandler PropertyChanged;

        private Dictionary<string, int> Ratings = new Dictionary<string, int>();

        public TourRatingForm(TourExecutionDTO selectedTourExecution)
        {
            InitializeComponent();
            DataContext = this;

            PicturesPanel.ItemsSource = _pictures;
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
                _pictures.Clear();
                _picturePaths.Clear();

                foreach (var filePath in dlg.FileNames)
                {
                    try
                    {
                        string fileName = Guid.NewGuid().ToString() + Path.GetExtension(filePath);
                        string appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
                        string destinationDir = Path.Combine(appData, "BookingApp", "UserImages");
                        Directory.CreateDirectory(destinationDir);

                        string destPath = Path.Combine(destinationDir, fileName);
                        File.Copy(filePath, destPath, overwrite: false);

                        var image = new BitmapImage();
                        image.BeginInit();
                        image.UriSource = new Uri(destPath);
                        image.DecodePixelWidth = 300;
                        image.CacheOption = BitmapCacheOption.OnLoad;
                        image.EndInit();

                        _pictures.Add(image);
                        _picturePaths.Add(destPath);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Could not load image {filePath}: {ex.Message}");
                    }
                }
            }
        }

        private void Remove_Click(object sender, RoutedEventArgs e)
        {
            var button = (Button)sender;
            var image = (BitmapImage)button.DataContext;

            int index = _pictures.IndexOf(image);
            if (index >= 0)
            {
                _pictures.RemoveAt(index);
                _picturePaths.RemoveAt(index);
            }
        }



        private void Submit_Click(object sender, RoutedEventArgs e)
        {
            string comments = CommentsBox.Text;
            string picturePaths = string.Join(";", _picturePaths);


            if (!IsHostPresent())
            {
                MessageBox.Show(TranslationSource.Instance["CannotSubmit"], TranslationSource.Instance["Error"], MessageBoxButton.OK, MessageBoxImage.Error);
            }
            else
            {
                TourReview review = new TourReview(SelectedTourExecution.Id, SelectedTourExecution.ToModel().TouristAttendances.First().Tourist,
                    SelectedTourExecution.ToModel().TouristAttendances.First().JoinedAt, Ratings["Guide knowledge"],
                    Ratings["Guide language"], Ratings["Tour likeability"], comments,picturePaths, true);

                _repository.Save(review);

                MessageBox.Show(TranslationSource.Instance["Feedback"], TranslationSource.Instance["Success"], MessageBoxButton.OK, MessageBoxImage.Information);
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
