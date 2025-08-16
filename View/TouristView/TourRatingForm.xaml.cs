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

namespace BookingApp.View
{
    /// <summary>
    /// Interaction logic for TourRatingForm.xaml
    /// </summary>
    public partial class TourRatingForm : Window, INotifyPropertyChanged
    {
        /*public ObservableCollection<StarItem> GuideKnowledgeStars { get; set; }
        public ObservableCollection<StarItem> GuideLanguageStars { get; set; }
        public ObservableCollection<StarItem> TourLikeabilityStars { get; set; }*/

        public TourExecution SelectedTourExecution { get; set; }

        private const string FilledStarPath = "/Resources/Images/star.png";
        private const string EmptyStarPath = "/Resources/Images/empty_star.png";

        public event PropertyChangedEventHandler PropertyChanged;

        public TourRatingForm(TourExecution selectedTourExecution)
        {
            InitializeComponent();
            DataContext = this;

            /*GuideKnowledgeStars = CreateStarCollection(0);
            GuideLanguageStars = CreateStarCollection(0);
            TourLikeabilityStars = CreateStarCollection(0);*/
            SelectedTourExecution = selectedTourExecution;
        }

        /*private ObservableCollection<StarItem> CreateStarCollection(int rating)
        {
            var stars = new ObservableCollection<StarItem>();
            for (int i = 1; i <= 5; i++)
            {
                stars.Add(new StarItem
                {
                    Value = i,
                    IsFilled = i <= rating,
                    ImagePath = i <= rating ? FilledStarPath : EmptyStarPath
                });
            }
            return stars;
        }

        private void UpdateStars(ObservableCollection<StarItem> stars, int selectedValue)
        {
            foreach (var star in stars)
            {
                star.IsFilled = star.Value <= selectedValue;
                star.ImagePath = star.IsFilled ? FilledStarPath : EmptyStarPath;
            }
        }

        private void Star_Click(object sender, MouseButtonEventArgs e)
        {
            if (sender is System.Windows.Controls.Image img && img.DataContext is StarItem star)
            {
                if (GuideKnowledgeStars.Contains(star))
                {
                    UpdateStars(GuideKnowledgeStars, star.Value);
                    OnPropertyChanged(nameof(GuideKnowledgeStars));
                }
                else if (GuideLanguageStars.Contains(star))
                {
                    UpdateStars(GuideLanguageStars, star.Value);
                    OnPropertyChanged(nameof(GuideLanguageStars));
                }
                else if (TourLikeabilityStars.Contains(star))
                {
                    UpdateStars(TourLikeabilityStars, star.Value);
                    OnPropertyChanged(nameof(TourLikeabilityStars));
                }
            }
        }

        */
        private void Browse_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog();
            dlg.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";
            if (dlg.ShowDialog() == true)
            {
                PicturePathBox.Text = dlg.FileName;
            }
        }

        private void Submit_Click(object sender, RoutedEventArgs e)
        {
            /*int guideKnowledge = GetRatingValue(GuideKnowledgeStars);
            int guideLanguage = GetRatingValue(GuideLanguageStars);
            int tourLikeability = GetRatingValue(TourLikeabilityStars);*/

            string comments = CommentsBox.Text;
            string picturePath = PicturePathBox.Text;

            MessageBox.Show(
                /*$"Guide Knowledge: {guideKnowledge}\n" +
                $"Guide Language: {guideLanguage}\n" +
                $"Tour Likeability: {tourLikeability}\n" +*/
                $"Comments: {comments}\n" +
                $"Picture: {picturePath}");

            Close();
        }

        /*private int GetRatingValue(ObservableCollection<StarItem> stars)
        {
            int value = 0;
            foreach (var s in stars)
                if (s.IsFilled) value++;
            return value;
        }*/

        private void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
