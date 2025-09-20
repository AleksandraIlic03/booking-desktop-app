using BookingApp.DTO.OwnerDTO;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Input;
using System.Windows.Media.Imaging;

namespace BookingApp.ViewModels.OwnerViewModels
{
    public class AccommodationDetailsViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        private int _currentImageIndex;
        private AccommodationDTO _accommodation;

        public AccommodationDTO Accommodation
        {
            get => _accommodation;
            set
            {
                _accommodation = value;
                OnPropertyChanged(nameof(Accommodation));
            }
        }

        public ObservableCollection<ImageDTO> Images { get; }

        public ImageDTO CurrentImage => Images.Count > 0 ? Images[_currentImageIndex] : null;

        public BitmapImage CurrentBitmapImage
        {
            get
            {
                if (CurrentImage == null) return null;
                var bitmap = new BitmapImage();
                bitmap.BeginInit();
                bitmap.UriSource = new Uri(CurrentImage.Path, UriKind.RelativeOrAbsolute);
                bitmap.CacheOption = BitmapCacheOption.OnLoad;
                bitmap.EndInit();
                return bitmap;
            }
        }

        public ICommand NextImageCommand { get; }
        public ICommand PreviousImageCommand { get; }

        public AccommodationDetailsViewModel(AccommodationDTO accommodation)
        {
            Accommodation = accommodation;
            _currentImageIndex = 0;

            Images = new ObservableCollection<ImageDTO>(Accommodation.Images ?? new List<ImageDTO>());

            NextImageCommand = new RelayCommand(_ => ShowNextImage(), _ => CanGoNext());
            PreviousImageCommand = new RelayCommand(_ => ShowPreviousImage(), _ => CanGoPrevious());
        }

        private bool CanGoNext() => Images != null && _currentImageIndex < Images.Count - 1;
        private bool CanGoPrevious() => Images != null && _currentImageIndex > 0;

        public void ShowNextImage()
        {
            if (CanGoNext())
            {
                _currentImageIndex++;
                OnPropertyChanged(nameof(CurrentImage));
                OnPropertyChanged(nameof(CurrentBitmapImage));
            }
        }

        public void ShowPreviousImage()
        {
            if (CanGoPrevious())
            {
                _currentImageIndex--;
                OnPropertyChanged(nameof(CurrentImage));
                OnPropertyChanged(nameof(CurrentBitmapImage));
            }
        }

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    public class RelayCommand : ICommand
    {
        private readonly Action<object> _execute;
        private readonly Predicate<object> _canExecute;

        public RelayCommand(Action<object> execute, Predicate<object> canExecute = null)
        {
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }

        public bool CanExecute(object parameter) => _canExecute?.Invoke(parameter) ?? true;
        public void Execute(object parameter) => _execute(parameter);

        public event EventHandler CanExecuteChanged
        {
            add => CommandManager.RequerySuggested += value;
            remove => CommandManager.RequerySuggested -= value;
        }
    }
}
