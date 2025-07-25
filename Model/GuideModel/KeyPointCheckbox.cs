using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingApp.Model.GuideModel
{
    public class KeyPointCheckbox : INotifyPropertyChanged
    {
        public KeyPoint KeyPoint { get; set; }

        private bool _isChecked;
        public bool IsChecked
        {
            get => _isChecked;
            set
            {
                if (_isChecked != value)
                {
                    _isChecked = value;
                    OnPropertyChanged(nameof(IsChecked));
                    OnCheckedChanged?.Invoke(this);
                }
            }
        }

        private bool _isEnabled;
        public bool IsEnabled
        {
            get => _isEnabled;
            set
            {
                if (_isEnabled != value)
                {
                    _isEnabled = value;
                    OnPropertyChanged(nameof(IsEnabled));
                }
            }
        }

        public Action<KeyPointCheckbox> OnCheckedChanged { get; set; }

        public KeyPointCheckbox(KeyPoint keyPoint)
        {
            KeyPoint = keyPoint;
            IsChecked = false;
            IsEnabled = false;
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string name)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }

}
