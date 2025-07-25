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

namespace BookingApp.View
{
    /// <summary>
    /// Interaction logic for TourRatingForm.xaml
    /// </summary>
    public partial class TourRatingForm : Window
    {
        public ObservableCollection<Star> GuideKnowledgeStars { get; set; } = new();
        public ObservableCollection<Star> GuideLanguageStars { get; set; } = new();
        public ObservableCollection<Star> TourLikeabilityStars { get; set; } = new();

        public TourExecution TourExecution { get; set; }
        public TourRatingForm(TourExecution tourExecution)
        {
            InitializeComponent();
            Title = "Rate Tour";
            DataContext = this;
            TourExecution = tourExecution;
            InitializeStars();
        }

        private void GuideKnowledge_StarClicked(object sender, MouseButtonEventArgs e)
        {
            var star = (sender as System.Windows.Controls.Image)?.DataContext as Star;
            if (star != null)
            {
                LoadStars(GuideKnowledgeStars, star.Index + 1);
            }
        }

        private void GuideLanguage_StarClicked(object sender, MouseButtonEventArgs e)
        {
            var star = (sender as System.Windows.Controls.Image)?.DataContext as Star;
            if (star != null)
            {
                LoadStars(GuideLanguageStars, star.Index + 1);
            }
        }

        private void TourLikeability_StarClicked(object sender, MouseButtonEventArgs e)
        {
            var star = (sender as System.Windows.Controls.Image)?.DataContext as Star;
            if (star != null)
            {
                LoadStars(TourLikeabilityStars, star.Index + 1);
            }
        }

        private void LoadStars(ObservableCollection<Star> stars, int value)
        {
            stars.Clear();
            for (int i = 0; i < 5; i++)
            {
                stars.Add(new Star
                {
                    Index = i,
                    Icon = i < value ? "Resources/Images/star.png" : "Resources/Images/empty_star.png"
                });
            }
        }

        private void InitializeStars()
        {
            LoadStars(GuideKnowledgeStars, 0);
            LoadStars(GuideLanguageStars, 0);
            LoadStars(TourLikeabilityStars, 0);
        }
    }
}
