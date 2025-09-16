using BookingApp.Model.GuideModel;
using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace BookingApp.DTO.GuideDTO
{
    public class KeyPointCheckboxDTO : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        private KeyPointDTO _keyPoint;
        private bool _isChecked;
        private bool _isEnabled;

        public KeyPointDTO KeyPoint { get; set; }

        public bool IsChecked
        {
            get => _isChecked;
            set
            {
                if (_isChecked != value)
                {
                    _isChecked = value;
                    OnPropertyChanged();
                    OnCheckedChanged?.Invoke(this);
                }
            }
        }

        public bool IsEnabled
        {
            get => _isEnabled;
            set
            {
                if (_isEnabled != value)
                {
                    _isEnabled = value;
                    OnPropertyChanged();
                }
            }
        }

        public Action<KeyPointCheckboxDTO> OnCheckedChanged { get; set; }

        public KeyPointCheckboxDTO() { }

        public KeyPointCheckboxDTO(KeyPointDTO keyPoint)
        {
            KeyPoint = keyPoint;
            IsChecked = false;
            IsEnabled = false;
        }

        public KeyPointCheckboxDTO(KeyPointCheckbox model)
        {
            KeyPoint = new KeyPointDTO(model.KeyPoint);
            IsChecked = model.IsChecked;
            IsEnabled = model.IsEnabled;
        }

        public KeyPointCheckbox ToModel()
        {
            var model = new KeyPointCheckbox(KeyPoint.ToModel())
            {
                IsChecked = this.IsChecked,
                IsEnabled = this.IsEnabled
            };
            return model;
        }

        private void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
