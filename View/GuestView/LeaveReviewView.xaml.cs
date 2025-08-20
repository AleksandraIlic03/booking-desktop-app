using BookingApp.Model;
using BookingApp.Model.OwnerModel;
using BookingApp.Repository.GuestRepository;
using BookingApp.Repository.OwnerRepository;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace BookingApp.View
{
    public partial class LeaveReviewView : UserControl
    {
        private OwnerReviewRepository _ownerReviewRepository = new OwnerReviewRepository();
        private readonly AccommodationRepository _accommodationRepository = new AccommodationRepository();

        private ImageRepository _imageRepository = new ImageRepository();

        private int _reservationId = 1;
        private int hostBehaviorRating = 0;
        private int cleanlinessRating = 0;

        private ObservableCollection<Model.OwnerModel.Image> _imagePaths = new ObservableCollection<Model.OwnerModel.Image>();

        public Accommodation SelectedAccommodation { get; set; }

        private WebHostWindow _hostWindow;
        private User _user;
        private Type _previousView;

        public LeaveReviewView(User user, WebHostWindow hostWindow)
        {
            InitializeComponent();
            _user = user;
            _hostWindow = hostWindow;

            SelectedAccommodation = _accommodationRepository.GetById(_reservationId);

            DataContext = this;

            CleanlinessStarsTextBlock.Text = new string('☆', 5);
            BehaviorStarsTextBlock.Text = new string('☆', 5);
        }

        private void SubmitReview_Click(object sender, RoutedEventArgs e)
        {
            if (cleanlinessRating == 0 || hostBehaviorRating == 0)
            {
                MessageBox.Show("Molimo oceni i čistoću i korektnost vlasnika pre slanja.");
                return;
            }

            var review = new OwnerReview
            {
                ReservationId = _reservationId,
                OwnerBehavior = hostBehaviorRating,
                Cleanliness = cleanlinessRating,
                Comment = CommentTextBox.Text,
                Images = new List<Model.OwnerModel.Image>(_imagePaths),
                ReviewDate = DateTime.Now
            };

            _ownerReviewRepository.Save(review);
            MessageBox.Show("Recenzija je uspešno poslata!");

            ResetForm();
        }

        private void ResetForm()
        {
            cleanlinessRating = 0;
            hostBehaviorRating = 0;
            CommentTextBox.Text = "";
            _imagePaths.Clear();

            CleanlinessStarsTextBlock.Text = new string('☆', 5);
            BehaviorStarsTextBlock.Text = new string('☆', 5);
        }

        private void SelectImages_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog
            {
                Filter = "Image Files (*.png;*.jpg;*.jpeg)|*.png;*.jpg;*.jpeg",
                Multiselect = true
            };

            if (dialog.ShowDialog() == true)
            {
                foreach (string file in dialog.FileNames)
                {
                    string fileName = System.IO.Path.GetFileName(file);
                    string destDirectory = "../../../Resources/Images/";
                    string destPath = System.IO.Path.Combine(destDirectory, fileName);

                    // Ako već postoji slika s tim imenom, napravi jedinstveno ime
                    int counter = 1;
                    while (System.IO.File.Exists(destPath))
                    {
                        string nameWithoutExt = System.IO.Path.GetFileNameWithoutExtension(fileName);
                        string ext = System.IO.Path.GetExtension(fileName);
                        destPath = System.IO.Path.Combine(destDirectory, $"{nameWithoutExt}_{counter}{ext}");
                        counter++;
                    }

                    System.IO.File.Copy(file, destPath, overwrite: false);

                    Model.OwnerModel.Image newImage = new BookingApp.Model.OwnerModel.Image
                    {
                        Path = destPath.Replace("../../../", "") // Relativna putanja
                    };

                    _imageRepository.Save(newImage);
                    _imagePaths.Add(newImage);
                }
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            ResetForm();
        }

        private void CleanlinessStarsTextBlock_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            UpdateStarsRating(sender as TextBlock, e, ref cleanlinessRating);
        }

        private void BehaviorStarsTextBlock_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            UpdateStarsRating(sender as TextBlock, e, ref hostBehaviorRating);
        }

        private void UpdateStarsRating(TextBlock textBlock, MouseButtonEventArgs e, ref int rating)
        {
            if (textBlock == null) return;

            Point clickPosition = e.GetPosition(textBlock);
            double starWidth = textBlock.ActualWidth / 5;
            int clickedStar = Math.Min(5, (int)(clickPosition.X / starWidth) + 1);

            rating = clickedStar;
            textBlock.Text = new string('★', clickedStar) + new string('☆', 5 - clickedStar);
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Window.GetWindow(this)?.Close();
        }

        private void Refresh_Click(object sender, RoutedEventArgs e)
        {
            Window.GetWindow(this)?.Close();
        }
    }
}
