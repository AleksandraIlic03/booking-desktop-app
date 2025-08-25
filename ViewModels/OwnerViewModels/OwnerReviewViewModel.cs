using BookingApp.Model;
using BookingApp.Repository;
using BookingApp.Repository.GuestRepository;
using BookingApp.Repository.OwnerRepository;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;

namespace  BookingApp.ViewModels.OwnerViewModels
{
    public class OwnerReviewViewModel : INotifyPropertyChanged
    {
        public int Id { get; set; }
        public int ReservationId { get; set; }
        public int Cleanliness { get; set; }
        public int OwnerBehavior { get; set; }
        public string Comment { get; set; }
        public string GuestName { get; set; }
        public string AccommodationName { get; set; }
        public int Year => ReviewDateProperty.Year;

        public ObservableCollection<string> Images { get; set; } = new ObservableCollection<string>();
        public DateTime ReviewDateProperty { get; set; }

        // Prikaz zvezdica kao string ★★★☆☆
        public string CleanlinessStars => GenerateStars(Cleanliness);
        public string OwnerBehaviorStars => GenerateStars(OwnerBehavior);

        private string GenerateStars(int rating)
        {
            int filled = Math.Clamp(rating, 0, 5);
            int empty = 5 - filled;
            return new string('★', filled) + new string('☆', empty);
        }

        public event PropertyChangedEventHandler PropertyChanged;

        public static OwnerReviewViewModel FromOwnerReview(OwnerReview review)
        {
            // Instanciraj repozitorijume (možeš kasnije ovo poboljšati da ih prosleđuješ spolja)
            var reservationRepo = new ReservationRepository();
            var userRepo = new UserRepository();
            var accommodationRepo = new AccommodationRepository();

            var reservation = reservationRepo.GetById(review.ReservationId);
            var guest = reservation != null ? userRepo.GetById(reservation.GuestId) : null; 
            var accommodation = reservation != null ? accommodationRepo.GetById(reservation.AccommodationId) : null;
         


            return new OwnerReviewViewModel
            {
                Id = review.Id,
                ReservationId = review.ReservationId,
                Cleanliness = review.Cleanliness,
                OwnerBehavior = review.OwnerBehavior,
                Comment = review.Comment,
                ReviewDateProperty = review.ReviewDate,
                GuestName = guest?.Username ?? "Nepoznat gost",
                AccommodationName = accommodation?.Name ?? "Nepoznato",
                Images = new ObservableCollection<string>(review.Images.Select(img => img.Path))
            };
        }
    }
}
