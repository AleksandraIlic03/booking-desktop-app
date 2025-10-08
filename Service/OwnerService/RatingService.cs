// RatingService.cs
using BookingApp.Model;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;

namespace BookingApp.Service.OwnerService
{
    public class RatingService
    {
        public void ToggleCleanliness(ReservationDTO res, int clickedRating)
        {
            res.Cleanliness = res.Cleanliness == clickedRating ? 0 : clickedRating;
        }

        public void ToggleRuleRespect(ReservationDTO res, int clickedRating)
        {
            res.RuleRespect = res.RuleRespect == clickedRating ? 0 : clickedRating;
        }

        public void UpdateCleanlinessStars(ReservationDTO res, Panel starsPanel)
        {
            UpdateStars(res.Cleanliness, starsPanel);
        }

        public void UpdateRuleRespectStars(ReservationDTO res, Panel starsPanel)
        {
            UpdateStars(res.RuleRespect, starsPanel);
        }

        private void UpdateStars(int rating, Panel starsPanel)
        {
            foreach (ToggleButton star in starsPanel.Children)
            {
                int starNumber = int.Parse(star.Tag.ToString()!);
                star.IsChecked = starNumber <= rating;
                star.Content = starNumber <= rating ? "★" : "☆";
                star.Foreground = starNumber <= rating ? Brushes.Gold : Brushes.Gray;
            }
        }

        public void CancelRating(ReservationDTO res)
        {   
            res.Cleanliness = 0;
            res.RuleRespect = 0;
            res.Comment = string.Empty;
        }
    }
}
