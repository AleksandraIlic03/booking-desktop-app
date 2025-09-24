using BookingApp.Model.GuideModel;
using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace BookingApp.DTO.GuideDTO
{
    public class KeyPointDTO : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        private int _order;
        private string _name = "";

        public int Order
        {
            get => _order;
            set { _order = value; OnPropertyChanged(); }
        }

        public string Name
        {
            get => _name;
            set { _name = value; OnPropertyChanged(); }
        }

        public KeyPointDTO() { }

        public KeyPointDTO(KeyPoint keyPoint)
        {
            Order = keyPoint.Order;
            Name = keyPoint.Name;
        }

        public KeyPoint ToModel()
        {
            return new KeyPoint
            {
                Order = this.Order,
                Name = this.Name
            };
        }

        public override string ToString()
        {
            return $"{Order}. {Name}";
        }

        public string OrderName => $"{Order}. {Name}";

        private void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

            if (propertyName == nameof(Order) || propertyName == nameof(Name))
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(OrderName)));
        }
    }
}
