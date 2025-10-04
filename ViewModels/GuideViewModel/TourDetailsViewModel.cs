using BookingApp.DTO.GuideDTO;
using BookingApp.Utill;
using System.Windows.Input;

namespace BookingApp.ViewModels
{
    public class TourDetailsViewModel
    {
        public TourDTO Tour { get; }
        public TourDetailsViewModel(TourDTO tour)
        {
            Tour = tour;
        }
    }
}
