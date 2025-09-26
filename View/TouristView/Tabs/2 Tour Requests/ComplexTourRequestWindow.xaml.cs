using BookingApp.View.TouristView.ComplexTourRequest;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;

namespace BookingApp.View.TouristView.Tabs._2_Tour_Requests
{
    /// <summary>
    /// Interaction logic for ComplexTourRequestWindow.xaml
    /// </summary>
    public partial class ComplexTourRequestWindow : Window, INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private ObservableCollection<PartDisplayViewModel> _parts = new ObservableCollection<PartDisplayViewModel>();
        public ObservableCollection<PartDisplayViewModel> Parts
        {
            get => _parts;
            set { _parts = value; OnPropertyChanged(nameof(Parts)); }
        }

        private List<TourPartData> _partDataList = new List<TourPartData>();

        public ComplexTourRequestWindow()
        {
            InitializeComponent();
            this.DataContext = this;
        }

        private void AddPart_Click(object sender, RoutedEventArgs e)
        {
            var partWindow = new TourPartWindow(); // Za novi part, prosledi null
            if (partWindow.ShowDialog() == true)
            {
                var data = partWindow.PartData;
                _partDataList.Add(data);

                // Dodaj display model
                int index = _partDataList.Count;
                Parts.Add(new PartDisplayViewModel
                {
                    Header = $"Part {index}",
                    CityInfo = $"City: {data.City ?? "N/A"}",
                    CountryInfo = $"Country: {data.Country ?? "N/A"}",
                    LanguageInfo = $"Language: {data.Language ?? "N/A"}",
                    DescriptionInfo = $"Description: {data.Description ?? "N/A"}",
                    DatesInfo = $"Dates: {data.Earliest?.ToShortDateString() ?? "N/A"} to {data.Latest?.ToShortDateString() ?? "N/A"}",
                    Tourists = new ObservableCollection<TouristInfo>(data.Tourists)
                });
            }
        }

        private void SendRequest_Click(object sender, RoutedEventArgs e)
        {
            if (_partDataList.Count < 2)
            {
                MessageBox.Show("You must have at least two parts to send a complex tour request!", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Ovde implementiraj slanje zahteva sa _partDataList
            MessageBox.Show($"Request with {_partDataList.Count} parts sent!");
            this.Close(); // ili clear, po potrebi
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }

    // ViewModel za prikaz u ListBox-u
    public class PartDisplayViewModel
    {
        public string Header { get; set; }
        public string CityInfo { get; set; }
        public string CountryInfo { get; set; }
        public string LanguageInfo { get; set; }
        public string DescriptionInfo { get; set; }
        public string DatesInfo { get; set; }
        public ObservableCollection<TouristInfo> Tourists { get; set; } = new ObservableCollection<TouristInfo>();
    }
}