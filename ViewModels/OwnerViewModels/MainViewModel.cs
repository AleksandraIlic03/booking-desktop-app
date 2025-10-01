using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;
namespace BookingApp.ViewModels.OwnerViewModels
{
    class MainViewModel
    {



        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged(string propertyName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

        private bool _isTooltipsEnabled = true;
        public bool IsTooltipsEnabled
        {
            get => _isTooltipsEnabled;
            set
            {
                if (_isTooltipsEnabled != value)
                {
                    _isTooltipsEnabled = value;
                    OnPropertyChanged(nameof(IsTooltipsEnabled));

                    App.AreTooltipsEnabled = value;
                    App.UpdateTooltipsState();
                }
            }
        }

    }
}
