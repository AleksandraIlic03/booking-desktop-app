using BookingApp.Utill.OwnerUtill;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace BookingApp.ViewModels.TouristViewModel
{
    public class ComplexTourRequestViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        public ObservableCollection<TourPartViewModel> Parts { get; } = new ObservableCollection<TourPartViewModel>();

        private TourPartViewModel _selectedPart;
        public TourPartViewModel SelectedPart
        {
            get => _selectedPart;
            set { _selectedPart = value; OnPropertyChanged(); }
        }

        public ICommand AddPartCommand { get; }
        public ICommand SendRequestCommand { get; }
        public ICommand CancelCommand { get; }

        public ComplexTourRequestViewModel()
        {
            AddPartCommand = new RelayCommand(_ => AddPart());
            SendRequestCommand = new RelayCommand(_ => SendRequest());
            CancelCommand = new RelayCommand(_ => Cancel());

            // Dodajemo dva prazna parta na startu
            AddPart();
            AddPart();
        }

        private void AddPart()
        {
            var part = new TourPartViewModel { Header = $"Part {Parts.Count + 1}" };
            Parts.Add(part);
            SelectedPart = part;
        }

        private void SendRequest()
        {
            if (Parts.Count < 2)
            {
                System.Windows.MessageBox.Show("You must have at least two parts to send a complex tour request!");
                return;
            }

            // Ovde možeš dodati validaciju da li su polja popunjena ako treba
            System.Windows.MessageBox.Show($"Request with {Parts.Count} parts sent!");
        }

        private void Cancel()
        {
            Parts.Clear();
            AddPart();
            AddPart();
        }
    }
}